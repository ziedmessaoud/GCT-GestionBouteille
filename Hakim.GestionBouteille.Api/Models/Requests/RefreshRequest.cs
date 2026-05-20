namespace Hakim.GestionBouteille.Api.Models.Requests
{
    public class RefreshRequest
    {
        public string RefreshToken { get; set; }
        public string DeviceInfo   { get; set; }
    }
}
