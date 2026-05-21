using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace CodePulse.API.Controllers
{
    //https://localhost:5001/api/categories
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository CategoryRepository;
        public CategoriesController(ICategoryRepository categoryRepository)
        {
            CategoryRepository = categoryRepository;
        }


        [HttpPost]
        public async Task<IActionResult> Store(CategoryRequestDto categoryRequestDto) {

            //Map DTO to Domain Model

            var category = new Category
            {
                Name = categoryRequestDto.Name,
                UrlHandle = categoryRequestDto.UrlHandle,
            };

            //Pass Domain Model to Repository
            category = await CategoryRepository.StoreAsync(category);

            //Map Domain Model to Response DTO

            var categoryResponseDto = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle,
            };
            return Ok(categoryResponseDto);
        }
    }
}


/*
https://laravel.com/docs/13.x/controllers#basic-controller

Verb	URI	                    Action	Route Name
GET	    /photos	                index	photos.index
GET	    /photos/create	        create	photos.create
POST	/photos	                store	 photos.store
GET	    /photos/{photo}	        show	photos.show
GET	    /photos/{photo}/edit	edit	photos.edit
PUT /PATCH	/photos/{photo}	    update	photos.update
DELETE	/photos/{photo}	        destroy	photos.destroy
 */