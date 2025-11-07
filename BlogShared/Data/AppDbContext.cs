using Microsoft.EntityFrameworkCore;
using BlogShared.Models;

namespace BlogShared.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<VideoGame> VideoGames => Set<VideoGame>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VideoGame>().HasData(
                new VideoGame { Id = 1, Title = "The Legend of Zelda: Breath of the Wild", Publisher = "Nintendo", ReleaseYear = 2017 },
                new VideoGame { Id = 2, Title = "Cyberpunk 2077", Publisher = "CD Projekt", ReleaseYear = 2020 },
                new VideoGame { Id = 3, Title = "God of War", Publisher = "Sony", ReleaseYear = 2018 }
            );
        }
    }
}
