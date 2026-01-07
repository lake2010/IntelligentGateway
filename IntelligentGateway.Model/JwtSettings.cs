namespace IntelligentGateway.Model
{
    public class JwtSettings
    {

        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string SecretKey { get; set; }
    }
    public class JwtToken
    {
        public string Token { get; set; }
    }
}