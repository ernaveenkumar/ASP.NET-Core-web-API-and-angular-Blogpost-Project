using CodePulse.API.Repositories.Implementation;
using CodePulse.API.Repositories.Interface;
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



            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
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

//DTOs: Create DTO classes for BlogPost and Category to define the data structure for API requests and responses. For example, you can create BlogPostDto, CreateBlogPostDto, UpdateBlogPostDto, CategoryDto, CreateCategoryDto, UpdateCategoryDto.

/*
 So we never send the domain model back to the client, but we send the DTO instead.
    So once the Dbcontext class is able to provide us with the list of domain model or the information about
    the domain model, we then do a mapping between the domain model and the DTO so that we can send the
    DTO back to the client if it is information coming from the client.

    For example, if the client wants to add a new resource, then we receive a DTO, which then we convert
    from DTO to domain model, and then we send the domain model using Entity Framework Core to the database.
 */

//Client <-> DTOs <-> API <-> Domain Models <-> Database : Use AutoMapper
//Controllers: BlogPostsController, CategoriesController

//After DTOs, we need to do mapping between Domain Models and DTOs. We can do this manually or we can use a library like AutoMapper to simplify the process. If we choose to do it manually, we can create Mapper classes that contain methods to convert between Domain Models and DTOs. For example, we can create BlogPostMapper and CategoryMapper classes with methods like ToDto and ToDomainModel.
//Use Injected DbContext in Controllers.


//Repository Pattern: Create repository interfaces and classes for BlogPost and Category to abstract away the data access logic. For example, you can create IBlogPostRepository and ICategoryRepository interfaces, and BlogPostRepository and CategoryRepository classes that implement these interfaces. The repositories will use the ApplicationDbContext to perform database operations.
//Controller <-> Repositories <-> DbContext <-> Database
//Repostory is responsible for performing database operations, and the controller will call the repository methods to interact with the database. This way, we can keep our controllers clean and focused on handling HTTP requests and responses, while the repositories handle the data access logic.
//Repositories: IBlogPostRepository, ICategoryRepository, BlogPostRepository, CategoryRepository
//To use this repository in the controller, we need to inject it in the service container in Program.cs using builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();


//Services: IBlogPostService, ICategoryService, BlogPostService, CategoryService

//DTOs: BlogPostDto, CategoryDto, CreateBlogPostDto, UpdateBlogPostDto, CreateCategoryDto, UpdateCategoryDto
//Mappers: IBlogPostMapper, ICategoryMapper, BlogPostMapper, CategoryMapper
//Data: ApplicationDbContext
