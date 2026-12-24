using System;
using System.Collections.Generic;
using UnityEngine;
using Vtcong.Core;

namespace DragonBallDemo
{
    public class SkillStage : CustomBehaviour, ILateUpdateBehaviour
    {
        public const float StageScale = 1f / 95f;
        static readonly Vector2 CasterPos = new(-260f, -250f);
        static readonly Vector2 TargetPos = new(260f, -250f);
        static readonly Vector2 EffectPos = new(0f, -150f);
        static readonly Vector2 ScreenPos = new(0f, 0f);
        const float MaxX = 560f;
        const float Knockback = 35f;
        const float Push = 150f;
        const float BlinkTime = 0.15f;
        const float DashSpeed = 900f;
        const float TeleportGap = 30f;
        const float MaxLift = 260f;

        [SerializeField] private DemoCatalogData _catalog;
        [SerializeField] private SpineView _caster;
        [SerializeField] private SpineView _target;
        [SerializeField] private EffectView _front;
        [SerializeField] private EffectView _back;
        [SerializeField] private RangeView _range;

        [NonSerialized] public bool ShowRange = true;

        class Actor
        {
            public SpineView View;
            public Vector2 Pos;
            public bool Flip;
            public Vector2 MoveFrom, MoveTo;
            public float MoveT0, MoveDur = -1f;
            public bool MoveEase, MoveKeepFlip;
            public string MoveAnim;
            public float LiftT0, LiftDur = -1f, LiftH, Lift;
            public float FadeT0, FadeDur = -1f, FadeFrom, FadeTo;
            public float[] ScaleCurve;
            public float ScaleT0, ScaleDur;
        }

        struct Cue
        {
            public float T;
            public Action Fn;
        }

        readonly Actor _a = new();
        readonly Actor _b = new();
        readonly List<Cue> _cues = new();
        float _time;
        float _speed = 1f;
        bool _stage;
        string _targetSpine;
        SkillMove _mv;
        SkillVisual _visual;
        Action<bool> _onHit;
        bool _areaOn;
        float _areaUntil;
        Vector2 _areaOrigin;
        Vector2 _areaAim;
        int _areaDir;

        public EffectView Front => _front;
        public EffectView Back => _back;
        public int ActiveEffects => _front.ActiveCount + _back.ActiveCount;
        public int EffectVertices => _front.VertexCount + _back.VertexCount;
        public Vector2 CasterStagePos => _a.Pos;
        public Vector2 TargetStagePos => _b.Pos;
        public bool IsBusy => _cues.Count > 0;
        public float LastCastGap { get; private set; } = -1f;
        public int LastHit { get; private set; } = -1;

        #region Public

        // khởi tạo nhân vật mục tiêu, hai lớp hiệu ứng và lớp vẽ tầm đánh
        public void StartClass()
        {
            _a.View = _caster;
            _b.View = _target;
            _target.StartClass();
            _front.StartClass();
            _back.StartClass();
            if (_range) _range.StartClass();
        }

        // đổi tốc độ cho mọi thứ trên sân khấu
        public void SetSpeed(float speed)
        {
            _speed = speed;
            _caster.Speed = speed;
            _target.Speed = speed;
            _front.Speed = speed;
            _back.Speed = speed;
        }

        // về chế độ xem một nhân vật: tắt mục tiêu, hiệu ứng và tầm đánh
        public void ShowSingle()
        {
            _front.Clear();
            _back.Clear();
            _target.Clear();
            if (_range) _range.Clear();
            _cues.Clear();
            _stage = false;
            _caster.Alpha = 1f;
        }

        // bán kính thân trên sân khấu; tầm đánh trong bảng gốc tính từ mép thân
        public static float BodyRadius(SpineView v) => v && v.HasSkeleton ? Mathf.Clamp(v.BodyWidth * 0.3f, 22f, 70f) : 40f;

        // phát skill: chạy/lao/dịch chuyển tới tầm, ra chiêu, trúng đòn, quay về chỗ cũ
        public bool PlaySkill(int skiId, string targetSpine, SkillMove mv, float moveSpeed, Action<bool> onHit)
        {
            SkillVisual v = _catalog.GetSkillVisual(skiId);
            if (v == null || !_caster.HasSkeleton) return false;
            ShowSingle();
            PlaceTarget(targetSpine);
            _stage = true;
            _time = 0f;
            _visual = v;
            _mv = mv ?? new SkillMove();
            _onHit = onHit;
            _areaOn = false;
            LastCastGap = -1f;
            LastHit = -1;
            ResetActor(_a, CasterPos, false);
            ResetActor(_b, TargetPos, true);
            if (_caster.HasAnimation("idle")) _caster.Play("idle");
            float castAt = 0f;
            if (_mv.self == 0)
            {
                float bodies = BodyRadius(_caster) + BodyRadius(_target);
                if (_mv.tp != 0)
                {
                    bool behind = _mv.tp == 2;
                    float gap = bodies + Mathf.Min(_mv.range, TeleportGap);
                    castAt = Blink(_a, 0f, new Vector2(TargetPos.x + (behind ? gap : -gap), CasterPos.y), behind);
                }
                else if (TargetPos.x - CasterPos.x > bodies + _mv.range)
                    castAt = Walk(_a, 0f, new Vector2(TargetPos.x - bodies - _mv.range, CasterPos.y), _mv.dash != 0 ? DashSpeed : Mathf.Max(moveSpeed, 60f));
            }
            if (castAt > 0f) foreach (SkillFxRef fx in v.cast) if (fx.mode == 1) ViewOf(fx).Play(fx.eff, _caster.GetBoneOnStage(fx.bone) + new Vector2(fx.x, fx.y), fx.delay);
            AddCue(castAt, () => Cast(castAt > 0f));
            return true;
        }

        // phát lặp một hiệu ứng đứng riêng giữa khung
        public void PlayEffect(int id)
        {
            _caster.Clear();
            ShowSingle();
            _caster.PlaceAt(Vector2.zero, StageScale, false);
            _front.Play(id, EffectPos, 0f, true);
        }

        // chạy chuyển động, mốc thời gian và vẽ tầm đánh mỗi frame
        public void OnBehaviourLateUpdate(float dt)
        {
            if (!_stage) return;
            _time += dt * _speed;
            Step(_a);
            Step(_b);
            for (int i = 0; i < _cues.Count; i++)
            {
                if (_time < _cues[i].T) continue;
                Action fn = _cues[i].Fn;
                _cues.RemoveAt(i--);
                fn();
            }
            if (!_range) return;
            if (!ShowRange || _mv.self != 0 || !_target.HasSkeleton)
            {
                _range.Clear();
                return;
            }
            _range.Draw(_a.Pos, BodyRadius(_caster), _b.Pos, BodyRadius(_target), _mv.range, _mv, _areaOn && _time <= _areaUntil, _areaOrigin, _areaDir, _areaAim);
        }

        #endregion

        #region Skill

        // ra chiêu tại chỗ đứng: animation, phóng to, hiệu ứng, đạn, mốc trúng đòn
        void Cast(bool moved)
        {
            SkillVisual v = _visual;
            LastCastGap = Mathf.Abs(_b.Pos.x - _a.Pos.x) - BodyRadius(_caster) - BodyRadius(_target);
            string anim = v.anim == "idle" && !string.IsNullOrEmpty(v.anim2) ? v.anim2 : v.anim;
            if (!string.IsNullOrEmpty(anim) && _caster.HasAnimation(anim)) _caster.PlayOnce(anim);
            float animDur = _caster.AnimationDuration(anim);
            if (animDur <= 0f) animDur = 0.8f;
            if (v.scaleK != null && v.scaleK.Length >= 4)
            {
                _a.ScaleCurve = v.scaleK;
                _a.ScaleT0 = _time;
                _a.ScaleDur = animDur;
            }
            foreach (SkillFxRef fx in v.cast) if (!(moved && fx.mode == 1)) Spawn(fx, _caster, 0f);
            float arrive = 0f;
            foreach (SkillBullet b in v.bullets)
            {
                Vector2 from = _caster.GetBoneOnStage(b.fromBone), to = _target.GetBoneOnStage(b.toBone);
                float travel = Vector2.Distance(from, to) / Mathf.Max(b.speed, 1f);
                foreach (SkillFxRef fx in b.effects)
                {
                    var offset = new Vector2(fx.x * Dir(_a), fx.y);
                    ViewOf(fx).PlayMoving(fx.eff, from + offset, to + offset, Mathf.Max(fx.delay, b.delay), travel, _a.Flip);
                }
                arrive = Mathf.Max(arrive, b.delay + travel);
            }
            float firstHit = float.MaxValue;
            foreach (SkillFxRef fx in v.hit)
            {
                Spawn(fx, _target, arrive);
                firstHit = Mathf.Min(firstHit, arrive + fx.delay);
            }
            foreach (SkillFxRef fx in v.screen) ViewOf(fx).Play(fx.eff, ScreenPos + new Vector2(fx.x * Dir(_a), fx.y), fx.delay, false, _a.Flip);
            float hit = firstHit < float.MaxValue ? firstHit : arrive > 0f ? arrive : animDur * 0.5f;
            if (_mv.self == 0)
            {
                _areaOn = true;
                _areaUntil = _time + Mathf.Max(animDur, hit + 0.4f);
                _areaOrigin = _a.Pos;
                _areaAim = _b.Pos;
                _areaDir = Dir(_a);
                AddCue(_time + hit, Hit);
            }
            float settle = _mv.self != 0 ? 0f : hit + (_mv.push != 0 ? 0.35f : 0.15f) + (_mv.lift != 0 ? 0.5f + Mathf.Min(_mv.lift, MaxLift) / 600f : 0f);
            AddCue(_time + Mathf.Max(animDur, settle) + 0.7f, ReturnHome);
        }

        // mục tiêu trúng đòn nếu nằm trong vùng sát thương: bị đánh, lùi, bị đẩy hoặc hất tung
        void Hit()
        {
            bool ok = InArea();
            LastHit = ok ? 1 : 0;
            _onHit?.Invoke(ok);
            if (!ok) return;
            if (_target.HasAnimation("damage")) _target.PlayOnce("damage");
            else if (_target.HasAnimation("hurt")) _target.PlayOnce("hurt");
            int dir = _b.Pos.x >= _a.Pos.x ? 1 : -1;
            float x = Mathf.Clamp(_b.Pos.x + dir * (_mv.push != 0 ? Push : Knockback), -MaxX, MaxX);
            Move(_b, _time, new Vector2(x, _b.Pos.y), _mv.push != 0 ? 0.35f : 0.12f, true, null);
            if (_mv.lift == 0) return;
            _b.LiftH = Mathf.Min(_mv.lift, MaxLift);
            _b.LiftT0 = _time;
            _b.LiftDur = 0.5f + _b.LiftH / 600f;
        }

        // mục tiêu có nằm trong vùng sát thương lúc trúng đòn hay không
        bool InArea()
        {
            float rt = BodyRadius(_target), dx = (_b.Pos.x - _areaOrigin.x) * _areaDir, dy = _b.Pos.y - _areaOrigin.y, d = Mathf.Sqrt(dx * dx + dy * dy);
            switch (_mv.geo)
            {
                case "rect": return dx + rt >= 0f && dx - rt <= _mv.ext && Mathf.Abs(dy) <= _mv.ang * 0.5f;
                case "sector": return d - rt <= _mv.ext && Mathf.Abs(Mathf.Atan2(dy, dx)) * Mathf.Rad2Deg <= _mv.ang * 0.5f;
                case "circle": return Vector2.Distance(_b.Pos, _areaAim) <= _mv.ext;
                case "circlemine": return d - rt <= _mv.ext;
                case "team":
                case "lock": return true;
                default: return d <= _mv.range + BodyRadius(_caster) + rt + 2f;
            }
        }

        // cả hai về chỗ đứng ban đầu
        void ReturnHome()
        {
            if (_mv.tp != 0 && _a.Pos.x != CasterPos.x) Blink(_a, _time, CasterPos, false);
            else if (Mathf.Abs(_a.Pos.x - CasterPos.x) >= 1f) WalkBack(_a, CasterPos, _mv.dash != 0 ? 600f : 200f, false);
            if (Mathf.Abs(_b.Pos.x - TargetPos.x) >= 1f) WalkBack(_b, TargetPos, 200f, true);
        }

        #endregion

        #region Motion

        // đặt lại một nhân vật đứng yên tại chỗ
        void ResetActor(Actor a, Vector2 pos, bool flip)
        {
            a.Pos = pos;
            a.Flip = flip;
            a.MoveDur = -1f;
            a.LiftDur = -1f;
            a.FadeDur = -1f;
            a.Lift = 0f;
            a.ScaleCurve = null;
            a.View.Alpha = 1f;
            a.View.PlaceAt(pos, StageScale, flip);
        }

        // chạy tới một điểm bằng animation move, trả thời điểm tới nơi
        float Walk(Actor a, float t, Vector2 to, float speed)
        {
            float dur = Mathf.Abs(to.x - a.Pos.x) / speed;
            Move(a, t, to, dur, false, a.View.HasAnimation("move") ? "move" : null);
            return t + dur;
        }

        // đi về chỗ cũ rồi quay mặt đúng hướng ban đầu
        void WalkBack(Actor a, Vector2 home, float speed, bool flipEnd)
        {
            float end = Walk(a, _time, home, speed);
            AddCue(end + 0.02f, () =>
            {
                a.Flip = flipEnd;
                a.View.PlaceAt(a.Pos, StageScale, a.Flip);
            });
        }

        // mờ đi, hiện ra ở điểm khác rồi rõ lại; trả thời điểm hiện xong
        float Blink(Actor a, float t, Vector2 to, bool faceLeft)
        {
            Fade(a, t, 1f, 0f);
            AddCue(t + BlinkTime, () =>
            {
                a.Pos = to;
                a.Flip = faceLeft;
                a.View.PlaceAt(a.Pos, StageScale, a.Flip);
                Fade(a, _time, 0f, 1f);
            });
            return t + BlinkTime * 2f;
        }

        // bắt đầu một đoạn di chuyển ngang
        void Move(Actor a, float t, Vector2 to, float dur, bool keepFlip, string anim)
        {
            a.MoveFrom = a.Pos;
            a.MoveTo = to;
            a.MoveT0 = t;
            a.MoveDur = Mathf.Max(dur, 0.001f);
            a.MoveEase = keepFlip;
            a.MoveKeepFlip = keepFlip;
            a.MoveAnim = anim;
            if (!keepFlip && Mathf.Abs(to.x - a.Pos.x) > 0.5f) a.Flip = to.x < a.Pos.x;
            if (anim != null) a.View.Play(anim);
        }

        // bắt đầu mờ dần hoặc rõ dần
        void Fade(Actor a, float t, float from, float to)
        {
            a.FadeT0 = t;
            a.FadeDur = BlinkTime;
            a.FadeFrom = from;
            a.FadeTo = to;
        }

        // cập nhật vị trí, độ cao, độ mờ, độ phóng to của một nhân vật
        void Step(Actor a)
        {
            if (!a.View.HasSkeleton) return;
            if (a.MoveDur > 0f && _time >= a.MoveT0)
            {
                float k = Mathf.Min(1f, (_time - a.MoveT0) / a.MoveDur);
                if (a.MoveEase) k = 1f - (1f - k) * (1f - k);
                a.Pos = Vector2.LerpUnclamped(a.MoveFrom, a.MoveTo, k);
                if (k >= 1f)
                {
                    a.MoveDur = -1f;
                    if (a.MoveAnim != null && a.View.CurrentAnimation == a.MoveAnim && a.View.HasAnimation("idle")) a.View.Play("idle");
                }
            }
            if (a.LiftDur > 0f)
            {
                float k = Mathf.Min(1f, (_time - a.LiftT0) / a.LiftDur);
                a.Lift = 4f * a.LiftH * k * (1f - k);
                if (k >= 1f) a.LiftDur = -1f;
            }
            if (a.FadeDur > 0f && _time >= a.FadeT0)
            {
                float k = Mathf.Min(1f, (_time - a.FadeT0) / a.FadeDur);
                a.View.Alpha = Mathf.Lerp(a.FadeFrom, a.FadeTo, k);
                if (k >= 1f) a.FadeDur = -1f;
            }
            float scale = 1f;
            if (a.ScaleCurve != null)
            {
                float k = Mathf.Min(1f, (_time - a.ScaleT0) / Mathf.Max(a.ScaleDur, 0.001f));
                scale = Curve(a.ScaleCurve, k);
                if (k >= 1f) a.ScaleCurve = null;
            }
            a.View.PlaceAt(a.Pos, StageScale, a.Flip, a.Lift, scale);
        }

        // nội suy tuyến tính đường cong phẳng [t0, v0, t1, v1, ...]
        static float Curve(float[] p, float k)
        {
            if (k <= p[0]) return p[1];
            for (int i = 2; i + 1 < p.Length; i += 2)
            {
                if (k > p[i]) continue;
                float t0 = p[i - 2], t1 = p[i];
                return Mathf.Lerp(p[i - 1], p[i + 1], t1 > t0 ? (k - t0) / (t1 - t0) : 1f);
            }
            return p[p.Length - 1];
        }

        #endregion

        #region Helpers

        // hẹn một việc tại thời điểm sân khấu t
        void AddCue(float t, Action fn) => _cues.Add(new Cue { T = t, Fn = fn });

        // hướng mặt: 1 sang phải, -1 sang trái
        static int Dir(Actor a) => a.Flip ? -1 : 1;

        // nạp và đặt nhân vật mục tiêu quay mặt sang trái
        void PlaceTarget(string spineId)
        {
            if (!_target.HasSkeleton || _targetSpine != spineId)
            {
                SpineAsset asset = _catalog.GetSpine(spineId);
                if (asset != null) _target.SetInfo(asset, false);
                _targetSpine = spineId;
            }
            if (_target.HasAnimation("idle")) _target.Play("idle");
            _target.PlaceAt(TargetPos, StageScale, true);
        }

        // phát một hiệu ứng gắn vào bone của nhân vật, độ lệch x và hướng lật theo người ra chiêu
        void Spawn(SkillFxRef fx, SpineView who, float extraDelay)
        {
            Vector2 pos = who.GetBoneOnStage(fx.bone) + new Vector2(fx.x * Dir(_a), fx.y);
            ViewOf(fx).Play(fx.eff, pos, fx.delay + extraDelay, false, _a.Flip);
        }

        // z dương vẽ trước nhân vật, còn lại vẽ phía sau
        EffectView ViewOf(SkillFxRef fx) => fx.z > 0 ? _front : _back;

        #endregion
    }
}
