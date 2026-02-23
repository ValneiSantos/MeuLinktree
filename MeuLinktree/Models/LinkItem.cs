namespace MeuLinktree.Models
{
    public class LinkItem
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Icone { get; set; } = string.Empty;
        public string CorFundo { get; set; } = string.Empty;
    }
}
