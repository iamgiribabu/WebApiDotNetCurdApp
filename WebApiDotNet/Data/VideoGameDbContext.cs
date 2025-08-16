using Microsoft.EntityFrameworkCore;
using WebApiDotNet.Model;

namespace WebApiDotNet.Data
{
    public class VideoGameDbContext(DbContextOptions<VideoGameDbContext> options) :
        DbContext(options)
    {
        public DbSet<VideoGame> VideoGames { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VideoGame>().HasData(
                new VideoGame
                {
                    Id = 1,
                    Title = "The Legend of Zelda: Breath of the Wild",
                    Platform = "Nintendo Switch",
                    Developer = "Nintendo EPD",
                    Publisher = "Nintendo"
                },
                new VideoGame
                {
                    Id = 2,
                    Title = "God of War",
                    Platform = "PlayStation 4",
                    Developer = "Santa Monica Studio",
                    Publisher = "Sony Interactive Entertainment"
                },
                new VideoGame
                {
                    Id = 3,
                    Title = "Halo Infinite",
                    Platform = "Xbox Series X/S",
                    Developer = "343 Industries",
                    Publisher = "Xbox Game Studios"
                }
            );
        }
    }

}