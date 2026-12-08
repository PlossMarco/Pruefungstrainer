namespace Pruefungstrainer.Models
{
    public class Frage
    {
        public int Id { get; set; }
        public string Titel { get; set; } = "";
        public string Text { get; set; } = "";
        public string Loesung { get; set; } = "";
        public int MaxPunkte { get; set; }
        public int ThemaId { get; set; }
        public Thema Thema { get; set; } = null!;
        public List<Antwortversuch> Antwortversuche { get; set; } = new();
    }
}
