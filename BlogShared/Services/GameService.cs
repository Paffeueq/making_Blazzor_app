using BlogShared.Data;
using BlogShared.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogShared.Services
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

        public async Task<VideoGame> GetByIdAsync(int id)
        {
            return await _db.VideoGames.FindAsync(id);
        }

        public async Task AddAsync(VideoGame game)
        {
            _db.VideoGames.Add(game);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(VideoGame game)
        {
            _db.VideoGames.Update(game);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var game = await _db.VideoGames.FindAsync(id);
            if (game != null)
            {
                _db.VideoGames.Remove(game);
                await _db.SaveChangesAsync();
            }
        }
    }
}
