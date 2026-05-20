using System;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class RefreshTokenRecord
    {
        public int              Id         { get; set; }
        public int              UserId     { get; set; }
        public string           TokenHash  { get; set; }
        public Guid             FamilyId   { get; set; }
        public DateTime         ExpiryDate { get; set; }
        public bool             IsRevoked  { get; set; }
        public DateTime         CreatedAt  { get; set; }
        public string           DeviceInfo { get; set; }
        public string           IPAddress  { get; set; }
    }
}
