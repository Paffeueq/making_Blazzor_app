using BlogShared.Data;      // AppDbContext
using BlogShared.Models;    // VideoGame
using BlogShared.Services;  // IGameService, GameService
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS - zezwól na żądania z BlogWasmNew (5197)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("http://localhost:5197", "https://localhost:7215")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Rejestracja DbContext z SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=videogames.db", b => b.MigrationsAssembly("BlogServer")));

// Rejestracja GameService
builder.Services.AddScoped<IGameService, GameService>();

var app = builder.Build();

// Aktywuj CORS
app.UseCors("AllowBlazor");

// --- ENDPOINTY CRUD ---

app.MapGet("/api/games", async (AppDbContext db) =>
    await db.VideoGames.ToListAsync());

app.MapGet("/api/games/{id}", async (int id, AppDbContext db) =>
    await db.VideoGames.FindAsync(id) is VideoGame game ? Results.Ok(game) : Results.NotFound());

app.MapPost("/api/games", async (VideoGame game, AppDbContext db) =>
{
    db.VideoGames.Add(game);
    await db.SaveChangesAsync();
    return Results.Created($"/api/games/{game.Id}", game);
});

app.MapPut("/api/games/{id}", async (int id, VideoGame inputGame, AppDbContext db) =>
{
    var game = await db.VideoGames.FindAsync(id);
    if (game == null) return Results.NotFound();

    game.Title = inputGame.Title;
    game.Publisher = inputGame.Publisher;
    game.ReleaseYear = inputGame.ReleaseYear;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/games/{id}", async (int id, AppDbContext db) =>
{
    var game = await db.VideoGames.FindAsync(id);
    if (game == null) return Results.NotFound();

    db.VideoGames.Remove(game);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
