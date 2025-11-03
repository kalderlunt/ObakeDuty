namespace ObakeDuty.Network.Security
{
    public static class TokenValidator
    {
        public static bool Validate(string token)
        {
            return !string.IsNullOrEmpty(token); // stub de base
        }
    }
}