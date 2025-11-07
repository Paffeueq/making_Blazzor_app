using BlogShared.Data;
using BlogShared.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogServer.Services
{
    public class GameService : IGameService
    {
        private readonly AppDbContext _db;

        public GameService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<VideoGame>> GetAllAsync()
        {
            return await _db.VideoGames.ToListAsync();
        }

        public async Task<VideoGame?> GetByIdAsync(int id)
        {
            return await _db.VideoGames.FindAsync(id);
        }

        public async Task<VideoGame> AddAsync(VideoGame game)
        {
            _db.VideoGames.Add(game);
            await _db.SaveChangesAsync();
            return game;
        }

        public async Task<bool> UpdateAsync(VideoGame game)
        {
            var existing = await _db.VideoGames.FindAsync(game.Id);
            if (existing == null) return false;

            existing.Title = game.Title;
            existing.Publisher = game.Publisher;
            existing.ReleaseYear = game.ReleaseYear;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var game = await _db.VideoGames.FindAsync(id);
            if (game == null) return false;

            _db.VideoGames.Remove(game);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
