namespace Pruefungstrainer.Models
{
    public class Thema
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Frage> Fragen { get; set; } = new();
    }
}
