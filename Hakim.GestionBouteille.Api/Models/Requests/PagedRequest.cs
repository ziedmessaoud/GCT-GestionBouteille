namespace Hakim.GestionBouteille.Api.Models.Requests
{
    public class PagedRequest
    {
        public int    Page   { get; set; } = 0;
        public int    Size   { get; set; } = 20;
        public string Filter { get; set; }

        public int Offset => Page * Size;

        public int SafeSize => (Size < 1 || Size > 100) ? 20 : Size;
    }
}
