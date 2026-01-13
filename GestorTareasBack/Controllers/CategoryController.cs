using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GestorTareasBack.Repository;
using GestorTareasBack.Models;

namespace GestorTareasBack.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly GestionTareasDbContext _dbContext;

        public CategoryController (GestionTareasDbContext context)
        {
            _dbContext = context; 
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            //var categories = _dbContext.Categorias.Select(category => new
            //{
            //    category.Id,
            //    category.Nombre,
            //    category.Descripcion
            //});

            List<Categorias> categories = _dbContext.Categorias.Select(category => new Categorias
            {
                    Id = category.Id,
                    Nombre = category.Nombre,
                    Descripcion = category.Descripcion,
                    FechaCreacion = category.FechaCreacion,
                    
            }).ToList();
            return Ok(categories);
        }

        [HttpGet("{idCategory}")]
        public async Task<IActionResult> GetCategory(int idCategory)
        {
            Categorias category = _dbContext.Categorias.Select(category => new Categorias
            {
                Id = category.Id,
                Nombre = category.Nombre,
                Descripcion = category.Descripcion,
                FechaCreacion = category.FechaCreacion,
            }
            ).Where(category => category.Id == idCategory).FirstOrDefault();

            return Ok(category);
        }

    }

}
