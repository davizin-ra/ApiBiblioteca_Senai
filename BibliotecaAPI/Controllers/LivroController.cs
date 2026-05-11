using BibliotecaAPI.Domains;
using BibliotecaAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroController : ControllerBase
    {
        private readonly LivroService _service;

        public LivroController(LivroService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult listarLivros()
        {
            List<Livro> livros = _service.listarLivros();

            return Ok(livros);
            //return StatusCode(200, livros);
        }

        [HttpGet("{id}")]

        public ActionResult listarLivroId(int id)
        {
            Livro livro = _service.listarLivroId(id);

            if (livro == null)
            {
                return NotFound("Livro não encontrado");
            }

            return Ok(livro);
        }

        [HttpPost]
        public ActionResult addLivro(Livro livro)
        {
            try
            {
                Livro novoLivro = _service.addLivro(livro);
                return Created();
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }

        [HttpPut("{id}")]
        public ActionResult updateLivro(int id, Livro livro)
        {
            bool atualizado = _service.updateLivro(id, livro);

            try
            {
                if (!atualizado)
                {
                    return NotFound("Livro não encontrado");
                }
                return Ok("Livro atualizado com sucesso");
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult deleteLivro(int id)
        {
            bool deletado = _service.deleteLivro(id);

            try
            {
                if (!deletado)
                {
                    return NotFound("Livro não encontrado");
                }
                return Ok("Livro removido com sucesso");
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }
    }
}
