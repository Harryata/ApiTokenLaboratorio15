using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiTokenLaboratorio15.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        // PASO 8:
        // Endpoint protegido: solo requiere un token válido.
        [Authorize]
        [HttpGet("sin-rol")]
        public IActionResult GetWithoutRole()
        {
            var persons = new[]
            {
                new { Id = 1, FirstName = "Jorge", LastName = "Atanacio" },
                new { Id = 2, FirstName = "Ana", LastName = "Lopez" },
                new { Id = 3, FirstName = "Carlos", LastName = "Perez" }
            };

            return Ok(persons);
        }

        // PASO 9:
        // Endpoint protegido: requiere token y rol Administrador.
        [Authorize(Roles = "Administrador")]
        [HttpGet("administrador")]
        public IActionResult GetAdministrator()
        {
            var persons = new[]
            {
                new { Id = 1, FirstName = "Jorge", LastName = "Administrador" },
                new { Id = 2, FirstName = "Ana", LastName = "Administradora" },
                new { Id = 3, FirstName = "Carlos", LastName = "Administrador" }
            };

            return Ok(persons);
        }

        // PASO 10:
        // Endpoint protegido: requiere token y rol Vendedor.
        [Authorize(Roles = "Vendedor")]
        [HttpGet("vendedor")]
        public IActionResult GetSeller()
        {
            var persons = new[]
            {
                new { Id = 1, FirstName = "Persona", LastName = "Vendedor" }
            };

            return Ok(persons);
        }
    }
}