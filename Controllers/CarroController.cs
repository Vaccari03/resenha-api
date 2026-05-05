using api_denovo.Models;
using Microsoft.AspNetCore.Mvc;

namespace api_denovo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro { Marca = "Ford", Modelo = "Fiesta", Ano = 2015 },
            new Carro { Marca = "Chevrolet", Modelo = "Onix", Ano = 2020 }
        };

        [HttpGet("ObterTodos")]
        public ActionResult<IEnumerable<Carro>> GetTodos()
        {
            return Ok(carros);
        }
    }
}