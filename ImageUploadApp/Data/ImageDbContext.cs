using ImageUploadApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ImageUploadApp.Data
{
    public class ImageDbContext : DbContext
    {
        public ImageDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Image> Images { get; set; }
    }
}
