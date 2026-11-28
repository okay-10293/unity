namespace OnlyPuzzle
{
    /// <summary>닉네임 규칙 검사. 걸린 규칙을 한 번에 하나씩만 알려준다.</summary>
    public static class NicknameChecker
    {
        static readonly string[] BannedWords =
        {
            "관리자", "운영자", "개발자", "admin", "gm", "only", "puzzle", "퍼즐",
            "guest", "손님", "익명", "닉네임", "nickname", "바보", "멍청이",
        };

        /// <returns>통과하면 null, 아니면 가장 먼저 걸린 규칙의 안내 문구.</returns>
        public static string Check(string nick, string id)
        {
            if (nick.Length == 0) return "닉네임을 입력해주세요.";
            if (nick.IndexOf(' ') >= 0) return "닉네임에 공백을 사용할 수 없습니다.";
            if (nick.Length != 3 && nick.Length != 5 && nick.Length != 7)
                return "닉네임은 3자, 5자 또는 7자여야 합니다.";

            foreach (char c in nick)
            {
                if (!(IsUpper(c) || IsLower(c) || IsDigit(c) || IsHangul(c)))
                    return "닉네임에는 한글, 영문, 숫자만 사용할 수 있습니다.";
            }

            if (IsDigit(nick[0])) return "닉네임은 숫자로 시작할 수 없습니다.";
            if (!Has(nick, IsUpper)) return "닉네임에 영문 대문자가 하나 이상 포함되어야 합니다.";
            if (!Has(nick, IsDigit)) return "닉네임에 숫자가 하나 이상 포함되어야 합니다.";
            if (!Has(nick, IsHangul)) return "닉네임에 한글이 한 글자 이상 포함되어야 합니다.";
            if (HasDuplicate(nick)) return "같은 글자를 두 번 이상 사용할 수 없습니다.";

            string lower = nick.ToLowerInvariant();
            foreach (var w in BannedWords)
                if (lower.Contains(w)) return "사용할 수 없는 단어가 포함되어 있습니다.";

            if (!string.IsNullOrEmpty(id) && lower.Contains(id.ToLowerInvariant()))
                return "닉네임에 아이디가 포함되어 있습니다.";

            return null;
        }

        static bool IsUpper(char c) => c >= 'A' && c <= 'Z';
        static bool IsLower(char c) => c >= 'a' && c <= 'z';
        static bool IsDigit(char c) => c >= '0' && c <= '9';
        static bool IsHangul(char c) => c >= '가' && c <= '힣';

        static bool Has(string s, System.Func<char, bool> f)
        {
            foreach (char c in s) if (f(c)) return true;
            return false;
        }

        static bool HasDuplicate(string s)
        {
            for (int i = 0; i < s.Length; i++)
                for (int j = i + 1; j < s.Length; j++)
                    if (s[i] == s[j]) return true;
            return false;
        }
    }
}
