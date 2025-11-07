using BlogShared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlogShared.Services
{
    public interface IGameService
    {
        Task<List<VideoGame>> GetAllAsync();
        Task<VideoGame> GetByIdAsync(int id);
        Task AddAsync(VideoGame game);
        Task UpdateAsync(VideoGame game);
        Task DeleteAsync(int id);
    }
}
