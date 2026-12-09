using System.ComponentModel.DataAnnotations;

namespace Pruefungstrainer.Models
{
    public class Thema
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Bitte einen Namen eingeben.")]
        [StringLength(70, ErrorMessage = "Höchstens 70 Zeichen.")]
        public string Name { get; set; } = "";
        public List<Frage> Fragen { get; set; } = new();
    }
}
