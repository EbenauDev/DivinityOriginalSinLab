using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Dominio.Services;
using Microsoft.AspNetCore.Mvc;

namespace DivinityOriginalSin.WepApi.Controllers
{

    [Route("api/Item/Livro")]
    [ApiController]
    public class ItemHabilidadeLivroController : ControllerBase
    {
        private readonly ILivroHabilidadeService _livroHabilidadeService;

        public ItemHabilidadeLivroController(ILivroHabilidadeService livroHabilidadeService)
        {
            _livroHabilidadeService = livroHabilidadeService;
        }

        [HttpGet("{id}/Recuperar")]
        public async Task<IActionResult> ObterLivroHabilidade([FromRoute] int id)
        {
            if (await _livroHabilidadeService.ObterLivroHabilidadePorIdAsync(id) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> CadastrarNovoLivroHabilidade([FromBody] LivroHabilidadeModel livroHabilidade)
        {
            if (await _livroHabilidadeService.NovoLivroHabilidadeAsync(livroHabilidade) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPut("Atualizar")]
        public async Task<IActionResult> AtualizarLivroHabilidade([FromBody] LivroHabilidadeModel livroHabilidade)
        {
            if (await _livroHabilidadeService.AtualizarLivroHabilidadeAsync(livroHabilidade) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPatch("Remover")]
        public async Task<IActionResult> RemoverLivroHabilidade([FromQuery] int id)
        {
            if (await _livroHabilidadeService.RemoverLivroHabilidadeAsync(id) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }
    }
}
