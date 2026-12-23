namespace MiniBank.Helpers 
{
    public class JwtSettings
    {
        
        public string SecretKey { get; set; } = string.Empty;
        public int ExpiryHours { get; set; } = 2;
        public string Issuer { get; set; } = "MiniBankAPI";
        public string Audience { get; set; } = "MiniBankClient";
    }
}