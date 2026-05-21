using CodePulse.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    //DbContext always work with the  Domain Models, so we need to add the DbSet for each domain model in the ApplicationDbContext class. This will allow us to perform database operations on the BlogPost and Category entities.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Category> Categories { get; set; }

      
    }
}
