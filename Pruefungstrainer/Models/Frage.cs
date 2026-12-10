using System.ComponentModel.DataAnnotations;

namespace Pruefungstrainer.Models
{
    public class Frage
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Bitte einen Titel eingeben.")]
        [StringLength(50, ErrorMessage = "Höchstens 50 Zeichen.")]
        public string Titel { get; set; } = "";
        [Required(ErrorMessage = "Bitte eine Frage eingeben.")]
        [StringLength(4000, ErrorMessage = "Höchstens 4000 Zeichen.")]
        public string Text { get; set; } = "";
        [Required(ErrorMessage = "Bitte eine Lösung eingeben.")]
        [StringLength(2000, ErrorMessage = "Höchstens 2000 Zeichen.")]
        [Display(Name = "Lösung")]
        public string Loesung { get; set; } = "";
        [Range(1, 30, ErrorMessage = "Die Höchstpunktzahl muss zwischen 1 und 30 liegen.")]
        [Display(Name = "Höchstpunktzahl")]
        public int MaxPunkte { get; set; }
        public int ThemaId { get; set; }
        public Thema? Thema { get; set; }
        public List<Antwortversuch> Antwortversuche { get; set; } = new();
    }
}
