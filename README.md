# Prüfungstrainer

Lernkarten-Webanwendung zur Vorbereitung auf die IHK-Abschlussprüfung für Fachinformatiker. Entsteht in der Projektwoche Webprogrammierung (08.–14.12.2026).

**Status:** Projektgerüst, Funktionen folgen.

## Geplante Funktionen

- Fragen anlegen, bearbeiten, löschen und nach Thema filtern
- Lernmodus: Frage beantworten, Lösung aufdecken, Punkte selbst vergeben
- Auswertung: Punktestand gesamt und pro Thema

## Technik

- ASP.NET Core (.NET 9), C#
- Razor Pages für die Verwaltung (serverseitiges Rendering)
- Web-API und JavaScript für den Lernmodus (clientseitiges Rendering)
- Entity Framework Core mit SQLite

## Starten

Voraussetzung: .NET 9 SDK (ab 9.0.200)

```bash
dotnet run --project Pruefungstrainer
```

Die Adresse steht danach in der Konsole.
