# Prüfungstrainer

Lernkarten-Webanwendung zur Vorbereitung auf die IHK-Abschlussprüfung für Fachinformatiker. Entsteht in der Projektwoche Webprogrammierung (08.–14.12.2026).

**Status:** Projektgerüst, Funktionen folgen.

## Geplante Funktionen

- Fragen anlegen, bearbeiten, löschen und nach Thema filtern
- Lernmodus: Frage beantworten, Lösung aufdecken, Punkte selbst vergeben
- Auswertung: Punktestand gesamt und pro Thema

## Technik

- ASP.NET Core (.NET 10), C#
- Razor Pages für die Verwaltung (serverseitiges Rendering)
- Web-API und JavaScript für den Lernmodus (clientseitiges Rendering)
- Entity Framework Core mit SQLite

## Starten

Voraussetzung: .NET 10 SDK oder neuer mit installierter ASP.NET-Core-10-Runtime

```bash
dotnet run --project Pruefungstrainer
```

Die Adresse steht danach in der Konsole.
