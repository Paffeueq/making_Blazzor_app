using BlogShared.Models;

namespace BlogServer.Services
{
    public interface IGameService
    {
        Task<List<VideoGame>> GetAllAsync();
        Task<VideoGame?> GetByIdAsync(int id);
        Task<VideoGame> AddAsync(VideoGame game);
        Task<bool> UpdateAsync(VideoGame game);
        Task<bool> DeleteAsync(int id);
    }
}
