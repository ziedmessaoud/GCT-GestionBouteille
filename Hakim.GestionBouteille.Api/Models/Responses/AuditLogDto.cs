using System;

namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class AuditLogDto
    {
        public int     Id          { get; set; }
        public int     UserId      { get; set; }
        public string  Username    { get; set; }
        public string  ActionType  { get; set; }
        public string  Module      { get; set; }
        public string  Description { get; set; }
        public int?    EntityId    { get; set; }
        public DateTime CreatedAt  { get; set; }
        public string  MachineName { get; set; }
        public string  IPAddress   { get; set; }
    }
}
