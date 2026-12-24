using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DragonBallDemo
{
    public static class MiniJson
    {
        // đọc chuỗi json thành Dictionary, List, double, string, bool
        public static object Parse(string json)
        {
            int i = 0;
            return ReadValue(json, ref i);
        }

        // đọc một giá trị bất kỳ tại vị trí hiện tại
        static object ReadValue(string s, ref int i)
        {
            SkipSpace(s, ref i);
            char c = s[i];
            if (c == '{') return ReadObject(s, ref i);
            if (c == '[') return ReadArray(s, ref i);
            if (c == '"') return ReadString(s, ref i);
            if (c == 't') return ReadLiteral(ref i, 4, true);
            if (c == 'f') return ReadLiteral(ref i, 5, false);
            if (c == 'n') return ReadLiteral(ref i, 4, null);
            return ReadNumber(s, ref i);
        }

        // bỏ qua từ khoá true/false/null và trả giá trị của nó
        static object ReadLiteral(ref int i, int length, object value)
        {
            i += length;
            return value;
        }

        // đọc object json
        static Dictionary<string, object> ReadObject(string s, ref int i)
        {
            var map = new Dictionary<string, object>();
            i++;
            SkipSpace(s, ref i);
            while (s[i] != '}')
            {
                string key = ReadString(s, ref i);
                SkipSpace(s, ref i);
                i++;
                map[key] = ReadValue(s, ref i);
                SkipSpace(s, ref i);
                if (s[i] == ',') i++;
                SkipSpace(s, ref i);
            }
            i++;
            return map;
        }

        // đọc mảng json
        static List<object> ReadArray(string s, ref int i)
        {
            var list = new List<object>();
            i++;
            SkipSpace(s, ref i);
            while (s[i] != ']')
            {
                list.Add(ReadValue(s, ref i));
                SkipSpace(s, ref i);
                if (s[i] == ',') i++;
                SkipSpace(s, ref i);
            }
            i++;
            return list;
        }

        // đọc chuỗi có xử lý ký tự escape
        static string ReadString(string s, ref int i)
        {
            var sb = new StringBuilder();
            i++;
            while (s[i] != '"')
            {
                char c = s[i++];
                sb.Append(c == '\\' ? Unescape(s, ref i) : c);
            }
            i++;
            return sb.ToString();
        }

        // đổi chuỗi escape sau dấu gạch chéo thành ký tự
        static char Unescape(string s, ref int i)
        {
            char e = s[i++];
            if (e == 'n') return '\n';
            if (e == 't') return '\t';
            if (e == 'r') return '\r';
            if (e == 'b') return '\b';
            if (e == 'f') return '\f';
            if (e != 'u') return e;
            char u = (char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber);
            i += 4;
            return u;
        }

        // đọc số thực
        static double ReadNumber(string s, ref int i)
        {
            int start = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            return double.Parse(s.Substring(start, i - start), CultureInfo.InvariantCulture);
        }

        // bỏ qua khoảng trắng
        static void SkipSpace(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }
    }
}
