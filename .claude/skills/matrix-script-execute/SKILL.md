---
name: matrix-script-execute
description: Compiles and executes C# code dynamically using Roslyn. Supports a full-code mode (default) and a body-only mode — see the skill body for the difference and for how to pass Unity object references as parameters.
---

# Script / Execute

## Modes

- **Full code mode** (default, `isMethodBody=false`): the `csharpCode` argument must define a complete class with a static method (no top-level statements).
- **Body-only mode** (`isMethodBody=true`): provide only the method body statements. The tool auto-generates the usings, class, and method header. When the body returns a value (`return go.name;`), the method returns `object` and the value comes back as the result; otherwise it is `void`. A `return x;` that sits only inside a lambda or local function keeps the method `void`. If some paths return a value, every path must (end with `return null;`).

## Passing Unity objects as parameters

Unity objects (`GameObject`, `Component`, etc.) can be passed as parameters using their `Ref` types (`GameObjectRef`, `ComponentRef`, etc.) or directly by type:

- `UnityEngine.GameObject` — resolves an actual GameObject from value `{"instanceID": N}`, `{"name": "..."}`, or `{"path": "..."}`.
- `UnityEngine.Component` (or any component subtype) — resolves from `{"instanceID": N}`.
- `Feeder.MCP.Data.GameObjectRef` — passes a `GameObjectRef` POCO directly; the method body calls `goRef.FindGameObject()` to resolve it.
- `Feeder.MCP.Data.ComponentRef` — passes a `ComponentRef` POCO.
- `Feeder.MCP.Data.ObjectRef` — passes a base `ObjectRef` POCO.

## Long runs

A call that runs longer than the project's tool timeout fails with a timeout. For code that is slow on purpose (a bake, a long simulation) pass `timeoutSeconds`; the server caps it (30 minutes by default). A domain reload cuts the call off: the error says so, and the code may have run in part.

## One call, many checks

Every call re-reads the whole conversation, so ten small calls cost about ten times one. Put related checks in one call that returns one compact table, and stop at the first failure with the check's name, so later checks do not run on a broken state. Return the values you need, not whole objects.

```csharp
var log = new System.Text.StringBuilder();
bool Check(string name, bool ok, object seen) { log.AppendLine($"{(ok ? "ok  " : "FAIL")} {name}: {seen}"); return ok; }
var player = GameObject.Find("Player");
if (!Check("player exists", player, player ? player.name : "null")) return log.ToString();
var rb = player.GetComponent<Rigidbody>();
if (!Check("rigidbody dynamic", rb && !rb.isKinematic, rb ? (object)rb.isKinematic : "no Rigidbody")) return log.ToString();
return log.ToString();
```

## Keeping data between calls

Running the same code again reuses the assembly loaded for it, so its `static` fields keep their values between those runs (a counter goes 1, 2, 3) until a domain reload (compile, entering play mode) clears them. Any change to the code or to the loaded assemblies compiles a new assembly with empty statics. Pass `freshAssembly=true` when the code must start from empty statics every time; that loads a new assembly per call, which Unity only frees on a domain reload. To share a value between different pieces of code, store it in the domain: `AppDomain.CurrentDomain.SetData("my-key", value)` and `AppDomain.CurrentDomain.GetData("my-key")`.

## Watching something change over time

The time between two calls includes your own thinking, often seconds, so polling from outside misses fast changes. Record inside Unity instead: register a callback that samples every frame, removes itself after N seconds, and keeps the samples in the domain; read them in a later call.

```csharp
var samples = new System.Collections.Generic.List<string>();
AppDomain.CurrentDomain.SetData("samples", samples);
var until = EditorApplication.timeSinceStartup + 5;
EditorApplication.CallbackFunction sample = null;
sample = () =>
{
    if (EditorApplication.timeSinceStartup > until) { EditorApplication.update -= sample; return; }
    samples.Add($"{Time.time:0.000} {Time.frameCount}");   // what you want to watch
};
EditorApplication.update += sample;
```

`EditorApplication.update` also runs while the editor window is in the background; in play mode `Application.onBeforeRender` runs once per rendered frame. Several agents can share one editor, so use keys of your own and never leave a callback registered.

## Async code

A method that returns a `Task` is not awaited: start the work, keep progress in the domain and read it in a later call.

## Cookbook: `Mx` helpers (body mode imports them; guards and Undo built in)

Know the member names before writing: read the code, or turn on `rql-schema` (off by default) and call it with `typeName`. A wrong guess costs a compile round trip. In body mode a bare `Object` and `Random` mean the `UnityEngine` ones; write `System.Random` for the other.

- `Mx.OpenScene(path, additive, ifDirty)` / `Mx.SaveScene(scene)` / `Mx.NewScene(path, ifDirty)` - `ifDirty`: `refuse` (default), `save`, `discard`.
- `Mx.CreateAsset(obj, path)` (never overwrites, makes folders) / `Mx.EnsureFolder(path)` / `Mx.TrashAsset(path)`.
- `Mx.Instantiate(prefabPath, parent)` (keeps the prefab link, one Undo step) / `Mx.EditPrefab(path, root => ...)`.
- `Mx.Call(objOrType, "Method", args)` - any method, private or static.
- `Mx.Shot(path, camera)` - PNG of the Game View or a camera, inside the project.
- Scene edits: `Undo.RecordObject(target, "Edit")` before the change, then `UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(go.scene)` (body mode does not import that namespace).
- A job you repeat for this project: make it a project tool (skill `matrix-tool-create`).

## How to Call

Call this tool through the MCP client connected to the local Matrix Bridge server.

Example input:
```json
{
  "csharpCode": "value",
  "className": "value",
  "methodName": "value",
  "parameters": {},
  "isMethodBody": false,
  "timeoutSeconds": 0,
  "freshAssembly": false
}
```

> For complex input, keep the payload as valid JSON and send it through your connected MCP client.

Read the /feeder-mcp-initial-setup skill for local connection setup.

## Input

| Name | Type | Required | Description |
|------|------|----------|-------------|
| `csharpCode` | `string` | No | The C#. Full mode, e.g. 'using UnityEngine; public class Script { public static void Main() { Debug.Log("Hi"); } }'. Body mode: statements only, e.g. 'go.SetActive(false);'; a 'return value;' becomes the result. |
| `className` | `string` | No | Class that holds the method; in body mode, the generated class name. |
| `methodName` | `string` | No | Static method to run; in body mode, the generated method name. |
| `parameters` | `any` | No | Method arguments as {name, typeName, value}. 'UnityEngine.GameObject' resolves from {"instanceID": N}, {"name": "..."} or {"path": "..."}; a Component type from {"instanceID": N}; 'Feeder.MCP.Data.GameObjectRef' / 'ComponentRef' / 'ObjectRef' pass the reference itself. |
| `isMethodBody` | `boolean` | No | true: csharpCode is a method body. Usings (System, UnityEngine, UnityEditor, Feeder.MCP.Editor; Object and Random are UnityEngine's), the class and the signature are generated; parameters become method arguments. |
| `timeoutSeconds` | `integer` | No | Seconds this call may run; 0 (default) keeps the tool timeout. The server caps it (30 minutes by default). |
| `freshAssembly` | `boolean` | No | true: load a new assembly for this call, so statics start empty. Default false reuses the assembly of identical code. |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "csharpCode": {
      "type": "string"
    },
    "className": {
      "type": "string"
    },
    "methodName": {
      "type": "string"
    },
    "parameters": {
      "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMemberList"
    },
    "isMethodBody": {
      "type": "boolean"
    },
    "timeoutSeconds": {
      "type": "integer"
    },
    "freshAssembly": {
      "type": "boolean"
    }
  },
  "$defs": {
    "Feeder.Reflect.Model.SerializedMemberList": {
      "type": "array",
      "items": {
        "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember"
      }
    },
    "Feeder.Reflect.Model.SerializedMember": {
      "type": "object",
      "properties": {
        "typeName": {
          "type": "string",
          "description": "Full type name. Eg: 'System.String', 'System.Int32', 'UnityEngine.Vector3', etc."
        },
        "name": {
          "type": "string",
          "description": "Object name."
        },
        "value": {
          "description": "Value of the object, serialized as a non stringified JSON element. Can be null if the value is not set. Can be default value if the value is an empty object or array json."
        },
        "fields": {
          "type": "array",
          "items": {
            "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember",
            "description": "Nested field value."
          },
          "description": "Fields of the object, serialized as a list of 'SerializedMember'."
        },
        "props": {
          "type": "array",
          "items": {
            "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember",
            "description": "Nested property value."
          },
          "description": "Properties of the object, serialized as a list of 'SerializedMember'."
        }
      },
      "required": [
        "typeName"
      ],
      "additionalProperties": false
    }
  }
}
```

## Output

### Output JSON Schema

```json
{
  "type": "object",
  "properties": {
    "result": {
      "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember"
    }
  },
  "$defs": {
    "Feeder.Reflect.Model.SerializedMemberList": {
      "type": "array",
      "items": {
        "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember"
      }
    },
    "Feeder.Reflect.Model.SerializedMember": {
      "type": "object",
      "properties": {
        "typeName": {
          "type": "string",
          "description": "Full type name. Eg: 'System.String', 'System.Int32', 'UnityEngine.Vector3', etc."
        },
        "name": {
          "type": "string",
          "description": "Object name."
        },
        "value": {
          "description": "Value of the object, serialized as a non stringified JSON element. Can be null if the value is not set. Can be default value if the value is an empty object or array json."
        },
        "fields": {
          "type": "array",
          "items": {
            "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember",
            "description": "Nested field value."
          },
          "description": "Fields of the object, serialized as a list of 'SerializedMember'."
        },
        "props": {
          "type": "array",
          "items": {
            "$ref": "#/$defs/Feeder.Reflect.Model.SerializedMember",
            "description": "Nested property value."
          },
          "description": "Properties of the object, serialized as a list of 'SerializedMember'."
        }
      },
      "required": [
        "typeName"
      ],
      "additionalProperties": false
    }
  },
  "required": [
    "result"
  ]
}
```

