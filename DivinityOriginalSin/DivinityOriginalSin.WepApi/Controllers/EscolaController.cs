using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Dominio.Services;
using Microsoft.AspNetCore.Mvc;

namespace DivinityOriginalSin.WepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EscolaController : ControllerBase
    {
        private readonly IEscolaService _escolaService;
        public EscolaController(IEscolaService escolaService)
        {
            _escolaService = escolaService;
        }

        [HttpGet("ListarTodas")]
        public async Task<IActionResult> ListarTodas()
        {
            if (await _escolaService.ObterTodasAsEscolas() is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }


        [HttpPost("Cadastrar")]
        public async Task<IActionResult> CadastrarNovaEscola([FromBody] EscolaModel escola)
        {
            if (await _escolaService.NovaEscolaAsync(escola) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPut("Atualizar")]
        public async Task<IActionResult> AtualizarEscola([FromBody] EscolaModel escola)
        {
            if (await _escolaService.AtualizarEscolaAsync(escola) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPatch("{escolaId}/Remover")]
        public async Task<IActionResult> RemoverEscolha([FromRoute] int escolaId)
        {
            if (await _escolaService.RemoverEscolaAsync(escolaId) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

    }
}
