namespace SimuladorAFT.Models
{
    public class TokenFromAFT
    {
        public  string access_token { get; set; }
        public  string token_type { get; set; }
        public  long expires_in { get; set; }
        public  string scope { get; set; }
        public string? refresh_token { get; set; }
        public long? refresh_expires_in { get; set; }
    }
}
