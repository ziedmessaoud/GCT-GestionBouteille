using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IAuthService
    {
        LoginResponse Login(string username, string password, string deviceInfo, string ipAddress);
        LoginResponse Refresh(string refreshToken, string deviceInfo, string ipAddress);
        void          Logout(string refreshToken);
    }
}
