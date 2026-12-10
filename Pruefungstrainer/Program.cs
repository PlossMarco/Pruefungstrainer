using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Pruefungstrainer.Data;
using Pruefungstrainer.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<PruefungstrainerContext>(options =>
    options.UseSqlite("Data Source=pruefungstrainer.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PruefungstrainerContext>();
    context.Database.Migrate();
    Beispieldaten.Einfuegen(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapGet("/api/fragen/zufall", async (int? themaId, PruefungstrainerContext db) =>
{
    var abfrage = db.Fragen.AsQueryable();

    if (themaId != null)
    {
        abfrage = abfrage.Where(f => f.ThemaId == themaId);
    }
    var frage = await abfrage
        .OrderBy(f => EF.Functions.Random())
        .Select(f => new { f.Id, f.Titel, f.Text, f.MaxPunkte, Thema = f.Thema!.Name })
        .FirstOrDefaultAsync();

    return frage is null ? Results.NotFound() :  Results.Ok(frage);
});

app.MapGet("/api/fragen/{id:int}/loesung", async (int id, PruefungstrainerContext db) =>
{
    var frage = await db.Fragen.FindAsync(id);
    return frage is null ? Results.NotFound() : Results.Ok(new { frage.Loesung });
});

app.MapPost("/api/antwortversuche", async (Antwortversuch antwortversuch, PruefungstrainerContext db) =>
{
    var frage = await db.Fragen.FindAsync(antwortversuch.FrageId);
    if (frage is null)
    {
        return Results.NotFound();
    }
    if (antwortversuch.ErreichtePunkte < 0 || antwortversuch.ErreichtePunkte > frage.MaxPunkte)
    {
        return Results.BadRequest("Die erreichten Punkte müssen zwischen 0 und " + frage.MaxPunkte + " liegen.");
    }
    antwortversuch.Zeitpunkt = DateTime.Now;
    db.Antwortversuche.Add(antwortversuch);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();
