namespace HCBAPI_JWT.DTOs
{
    public class LegacySignupRequest
    {
        public string Cscid { get; set; }
        public string Mobileno { get; set; }
        public string Pwd { get; set; }
    }

    public class LegacyLoginRequest
    {
        public string Userid { get; set; }
        public string Pwd { get; set; }
    }
}
