using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IUserService
    {
        PagedResult<UserDto> GetPaged(int page, int size, string filter, int? roleId);
        UserDto              GetById(int id);
        bool                 ChangePassword(int id, string currentPassword, string newPassword);
    }
}
