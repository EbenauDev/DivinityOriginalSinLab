using DivinityOriginalSin.WepApi.Aplicacao.Models;
using DivinityOriginalSin.WepApi.Dominio.Services.Personagem;
using Microsoft.AspNetCore.Mvc;

namespace DivinityOriginalSin.WepApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class PersonagemController : ControllerBase
    {


        [HttpPost]
        public async Task<IActionResult> CriarPersonagem(
            [FromServices] INovoPersonagemService _personagemService,
            [FromBody] NovoPersonagemModel personagem)
        {
            var resultado = await _personagemService.NovoPersonagemAsync(personagem);
            if (resultado.EhFalha)
                return BadRequest(resultado.Falha);
                
            return Ok(resultado.Sucesso);
        }
    }
}
