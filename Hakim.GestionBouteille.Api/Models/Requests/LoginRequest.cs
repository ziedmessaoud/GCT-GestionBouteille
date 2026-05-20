namespace Hakim.GestionBouteille.Api.Models.Requests
{
    public class LoginRequest
    {
        public string Username   { get; set; }
        public string Password   { get; set; }
        public string DeviceInfo { get; set; }   // optional, for device tracking
    }
}
