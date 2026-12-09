using Pruefungstrainer.Models;

namespace Pruefungstrainer.Data
{
    public static class Beispieldaten
    {
        public static void Einfuegen(PruefungstrainerContext context)
        {
            if (context.Fragen.Any()) { return; }

            var thema = new Thema { Name = "Datenbanken" };

            context.Fragen.Add(new Frage { Titel = "a", Text = "Antwort auf alles?", Loesung = "23", MaxPunkte = 10, Thema = thema});
            context.Fragen.Add(new Frage { Titel = "b", Text = "Grün?", Loesung = "immer", MaxPunkte = 10, Thema = thema});
            context.Fragen.Add(new Frage { Titel = "c", Text = "Warum?", Loesung = "darum", MaxPunkte = 10, Thema = thema });
            context.Fragen.Add(new Frage { Titel = "d", Text = "Lieblingszahl", Loesung = "489", MaxPunkte = 10, Thema = thema });
            context.Fragen.Add(new Frage { Titel = "e", Text = "Gute Frage?", Loesung = "Gute Frage", MaxPunkte = 10, Thema = thema });

            context.SaveChanges();
        }
    }
}