using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_denovo.Models;
using Microsoft.AspNetCore.Mvc;

namespace api_denovo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
        new Produto {id=1,Nome="notbook",Preco= 3555},
        new Produto {id=2,Nome="mouse",Preco= 55}
    };
        [HttpGet("ObtertodosProdutos")]
        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(produtos);
        }
    }
}