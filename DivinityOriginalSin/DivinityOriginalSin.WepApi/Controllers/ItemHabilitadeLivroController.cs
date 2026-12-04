using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Dominio.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace DivinityOriginalSin.WepApi.Controllers
{

    [Route("api/ItemHabilitade/Livro")]
    [ApiController]
    public class ItemHabilitadeLivroController : ControllerBase
    {
        private readonly ILivroHabilidadeServico _livroHabilidadeServico;

        public ItemHabilitadeLivroController(ILivroHabilidadeServico livroHabilidadeServico)
        {
            _livroHabilidadeServico = livroHabilidadeServico;
        }

        [HttpGet("{id}/Recuperar")]
        public async Task<IActionResult> ObterLivroHabilidade([FromRoute] int id)
        {
            if (await _livroHabilidadeServico.ObterLivroHabilidadePorIdAsync(id) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> CadastrarNovoLivroHabilidade([FromBody] LivroHabilidadeModel livroHabilidade)
        {
            if (await _livroHabilidadeServico.NovoLivroHabilidadeAsync(livroHabilidade) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPut("Atualizar")]
        public async Task<IActionResult> AtualizarLivroHabilidade([FromBody] LivroHabilidadeModel livroHabilidade)
        {
            if (await _livroHabilidadeServico.AtualizarLivroHabilidadeAsync(livroHabilidade) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPatch("Remover")]
        public async Task<IActionResult> RemoverLivroHabilidade([FromQuery] int id)
        {
            if (await _livroHabilidadeServico.RemoverLivroHabilidadeAsync(id) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }
    }
}
