using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CodePulse.API.Repositories.Implementation
{
    //we will never deal with DTO's inside the repository, we will only deal with domain models. The mapping between DTO and Domain Model will be done in the controller.
    //To use this repository in the controller, we need to inject it in the service container in Program.cs using builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext dbContext;

        public CategoryRepository(ApplicationDbContext dbContext)
        {
            // ctrl + .
            this.dbContext = dbContext;
        }
        public async Task<Category> StoreAsync(Category category)
        {
            await dbContext.Categories.AddAsync(category);
            await dbContext.SaveChangesAsync();
            return category;
        }
    }
}
