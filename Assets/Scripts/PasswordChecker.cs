namespace OnlyPuzzle
{
    /// <summary>비밀번호 규칙 검사. 위반한 규칙을 "하나씩" 알려준다. (한꺼번에 알려주지 않는다)</summary>
    public static class PasswordChecker
    {
        const string AllowedSymbols = "!@#$%^&*";

        static readonly string[] EasyWords =
        {
            "password", "passwd", "qwer", "asdf", "zxcv", "admin", "user", "test", "abcd",
            "iloveyou", "1q2w3e", "only", "puzzle", "game", "love", "korea",
            "비밀번호", "사랑", "게임", "퍼즐", "대한민국",
        };

        /// <returns>통과하면 null, 아니면 가장 먼저 걸린 규칙의 안내 문구.</returns>
        public static string Check(string pw, string id)
        {
            if (pw.Length < 8) return "비밀번호는 8자 이상이어야 합니다.";
            if (pw.Length > 20) return "비밀번호는 20자를 넘을 수 없습니다.";
            if (pw.IndexOf(' ') >= 0) return "비밀번호에 공백을 사용할 수 없습니다.";

            if (!Has(pw, IsUpper)) return "대문자가 하나 이상 포함되어야 합니다.";
            if (!Has(pw, IsLower)) return "소문자가 하나 이상 포함되어야 합니다.";
            if (!Has(pw, IsDigit)) return "숫자가 하나 이상 포함되어야 합니다.";
            if (!Has(pw, IsSymbol)) return "특수기호를 사용해야 합니다.";

            foreach (char c in pw)
            {
                if (!(IsUpper(c) || IsLower(c) || IsDigit(c) || IsSymbol(c) || IsHangul(c)))
                    return "사용할 수 없는 문자가 포함되어 있습니다.\n(사용 가능한 특수기호: ! @ # $ % ^ & *)";
            }

            if (!Has(pw, IsHangul)) return "한글이 한 글자 이상 포함되어야 합니다.";

            if (IsSymbol(pw[0]) || IsSymbol(pw[pw.Length - 1]))
                return "특수기호는 비밀번호의 맨 앞이나 맨 끝에 올 수 없습니다.";

            if (id.Length > 0 && pw.ToLowerInvariant().Contains(id.ToLowerInvariant()))
                return "비밀번호에 아이디가 포함되어 있습니다.";

            if (HasRepeat(pw)) return "같은 문자를 3번 이상 연속해서 사용할 수 없습니다.";
            if (HasDigitSequence(pw)) return "연속된 숫자(123, 321 등)는 사용할 수 없습니다.";
            if (IsEasy(pw)) return "너무 유추하기 쉬운 비밀번호입니다.";

            if (DigitSum(pw) % 7 != 0)
                return "오늘의 행운의 숫자는 7입니다.\n비밀번호에 포함된 숫자의 합이 7의 배수여야 합니다.";

            return null;
        }

        // ---- 글자 종류
        static bool IsUpper(char c) => c >= 'A' && c <= 'Z';
        static bool IsLower(char c) => c >= 'a' && c <= 'z';
        static bool IsDigit(char c) => c >= '0' && c <= '9';
        static bool IsSymbol(char c) => AllowedSymbols.IndexOf(c) >= 0;
        static bool IsHangul(char c) => c >= '가' && c <= '힣';

        static bool Has(string s, System.Func<char, bool> f)
        {
            foreach (char c in s) if (f(c)) return true;
            return false;
        }

        static bool HasRepeat(string s)
        {
            for (int i = 0; i + 2 < s.Length; i++)
                if (s[i] == s[i + 1] && s[i + 1] == s[i + 2]) return true;
            return false;
        }

        static bool HasDigitSequence(string s)
        {
            for (int i = 0; i + 2 < s.Length; i++)
            {
                char a = s[i], b = s[i + 1], c = s[i + 2];
                if (!(IsDigit(a) && IsDigit(b) && IsDigit(c))) continue;
                if ((b == a + 1 && c == b + 1) || (b == a - 1 && c == b - 1)) return true;
            }
            return false;
        }

        static bool IsEasy(string s)
        {
            string lower = s.ToLowerInvariant();
            foreach (var w in EasyWords) if (lower.Contains(w)) return true;
            return false;
        }

        static int DigitSum(string s)
        {
            int sum = 0;
            foreach (char c in s) if (IsDigit(c)) sum += c - '0';
            return sum;
        }
    }
}
