using Microsoft.EntityFrameworkCore;

namespace CodePulse.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<Data.ApplicationDbContext>(
                    options =>
                    {
                        options.UseSqlServer(builder.Configuration.GetConnectionString("CodePulseDbConnectionString"));
                    });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors(Options => Options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

//Domain Models: BlogPost, Category

//Install Nuget Pacakages: 1. Microsoft.EntityFrameworkCore.SqlServer,2. Microsoft.EntityFrameworkCore.Tools
//Microsoft.EntityFrameworkCore.SqlServer (according to .net version)
//Microsoft.EntityFrameworkCore.Tools (according to .net version)

//Data: ApplicationDbContext (for performing database operations)
//Connection String: Add connection string in appsettings.json
//Inject Dependency DbContext: In Program.cs, inject ApplicationDbContext in the service container using builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("CodePulseDbConnectionString")));

//Run Entity Framework Core Migrations: Use the Package Manager Console to run the following commands:
//1. Add-Migration "Name of InitialCreate" (This will create a migration file based on the current model)
//2. Update-Database (This will apply the migration to the database and create the necessary tables)



//Controllers: BlogPostsController, CategoriesController
//Services: IBlogPostService, ICategoryService, BlogPostService, CategoryService
//Repositories: IBlogPostRepository, ICategoryRepository, BlogPostRepository, CategoryRepository
//DTOs: BlogPostDto, CategoryDto, CreateBlogPostDto, UpdateBlogPostDto, CreateCategoryDto, UpdateCategoryDto
//Mappers: IBlogPostMapper, ICategoryMapper, BlogPostMapper, CategoryMapper
//Data: ApplicationDbContext
