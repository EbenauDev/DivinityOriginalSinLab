using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Dominio.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace DivinityOriginalSin.WepApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EscolaController : ControllerBase
    {
        private readonly IEscolaServico _escolaServico;
        public EscolaController(IEscolaServico escolaServico)
        {
            _escolaServico = escolaServico;
        }

        [HttpGet("ListarTodas")]
        public async Task<IActionResult> ListarTodas()
        {
            if (await _escolaServico.ObterTodasAsEscolas() is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }


        [HttpPost("Cadastrar")]
        public async Task<IActionResult> CadastrarNovaEscola([FromBody] EscolaModel escola)
        {
            if (await _escolaServico.NovaEscolaAsync(escola) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPut("Atualizar")]
        public async Task<IActionResult> AtualizarEscola([FromBody] EscolaModel escola)
        {
            if (await _escolaServico.AtualizarEscolaAsync(escola) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

        [HttpPatch("{escolaId}/Remover")]
        public async Task<IActionResult> RemoverEscolha([FromRoute] int escolaId)
        {
            if (await _escolaServico.RemoverEscolaAsync(escolaId) is var resultado && resultado.EhFalha)
            {
                return BadRequest(resultado.Falha);
            }
            return Ok(resultado.Sucesso);
        }

    }
}
