using FazendoAPI.Context;
using FazendoAPI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FazendoAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly AgendaContext _context;

        public ContatoController(AgendaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);
        }

        [HttpGet("ObterTodosOsContatos")]
        public IActionResult ObterTodosOsContatos()
        {
            var c = _context.Contatos.ToList(); // Carrega todos os contatos
            //var contato = _context.Contatos.Find(id);
            // if (contato == null)
            // {
            //     return NotFound(new { mensagem = "Contato não encontrado." });
            // }
            return Ok(c);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Contato contato)
        {
            var contatoBanco = _context.Contatos.Find(id);
            if (contatoBanco == null)
            {
                return NotFound(new { message = "Contato não encontrado." });
            }

            contatoBanco.Nome = contato.Nome;
            contatoBanco.Telefone = contato.Telefone;
            contatoBanco.Ativo = contato.Ativo;

            _context.Contatos.Update(contatoBanco);
            _context.SaveChanges();
            return Ok(new { message = "Contato atualizado com sucesso." });
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null)
            {
                return NotFound(new { message = "Contato não encontrado." });
            }

            _context.Contatos.Remove(contato);
            _context.SaveChanges();
            return Ok(new { message = "Contato removido com sucesso." });
        }
    }
}