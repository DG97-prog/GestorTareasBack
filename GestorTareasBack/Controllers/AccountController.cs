using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GestorTareasBack.Dtos;

namespace GestorTareasBack.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return Ok("ok");
        }

        [HttpGet("Example")]
        public async Task<IActionResult> GetExample()
        {
            var example = new Example();
            example.Nombre = "Dayana";
            example.Descripcion = "Pecosa deliciosa";
            example.Edad = 28;

            var example2 = new Example();
            example2.Nombre = "Julian";
            example2.Descripcion = "Pecosa deliciosa";
            example2.Edad = 32;

            var example3 = new Example();
            example3.Nombre = "Powder";
            example3.Descripcion = "Papi";
            example3.Edad = 7;

            List<Example> listExample = new List<Example>();
            listExample.Add(example);
            listExample.Add(example2);
            listExample.Add(example3);

            return Ok(listExample);
        }
    }
}
