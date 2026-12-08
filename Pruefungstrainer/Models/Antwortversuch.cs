namespace Pruefungstrainer.Models
{
    public class Antwortversuch
    {
        public int Id { get; set; }
        public int FrageId { get; set; }
        public Frage Frage { get; set; } = null!;
        public int ErreichtePunkte { get; set; }
        public DateTime Zeitpunkt { get; set; }
        
    }
}
