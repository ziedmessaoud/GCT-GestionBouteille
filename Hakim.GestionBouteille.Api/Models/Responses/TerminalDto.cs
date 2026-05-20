namespace Hakim.GestionBouteille.Api.Models.Responses
{
    public class TerminalDto
    {
        public string Id              { get; set; }
        public string Name            { get; set; }
        public string Code            { get; set; }
        public string Ip              { get; set; }
        public int    Port            { get; set; }
        public bool   ManagedByServer { get; set; }
    }
}
