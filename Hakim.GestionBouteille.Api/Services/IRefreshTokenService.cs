using System;
using Hakim.GestionBouteille.Api.Models.Responses;

namespace Hakim.GestionBouteille.Api.Services
{
    public interface IRefreshTokenService
    {
        string Issue(int userId, string deviceInfo, string ipAddress, out Guid familyId);
        string IssueInFamily(int userId, Guid familyId, string deviceInfo, string ipAddress);
        RefreshTokenRecord Lookup(string rawToken);
        void RevokeFamily(Guid familyId);
        void RevokeToken(string rawToken);
    }
}
