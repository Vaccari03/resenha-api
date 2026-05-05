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
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno {Id=10,Nome="saimon",Idade= 6},
            new Aluno {Id=267,Nome="vaccari",Idade= 9}
        };

        [HttpGet("ObtertodosProdutos")]
        public ActionResult<IEnumerable<Aluno>> GetTodos()
        {
            return Ok(alunos);
        }
    }
}