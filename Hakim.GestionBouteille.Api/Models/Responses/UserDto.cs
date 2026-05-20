using System.Collections.Generic;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class UserDto
    {
        public int          Id          { get; set; }
        public string       Username    { get; set; }
        public int          RoleId      { get; set; }
        public string       RoleName    { get; set; }
        public List<string> Permissions { get; set; }
    }
}
