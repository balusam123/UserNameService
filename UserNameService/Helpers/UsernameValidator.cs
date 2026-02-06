using System.Text.RegularExpressions;

namespace UserNameService.Helpers
{
    public static class UsernameValidator
    {
        private static readonly Regex Regex =
            new("^[a-zA-Z0-9]{6,30}$", RegexOptions.Compiled);

        public static bool IsValid(string username)
        {
            return Regex.IsMatch(username);
        }
    }
}
