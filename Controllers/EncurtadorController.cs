using EncurtadorDeURL.Interfaces;
using EncurtadorDeURL.Models;
using Microsoft.AspNetCore.Mvc;

namespace EncurtadorDeURL.Controllers
{
    [ApiController]
    [Route("")]
    public class EncurtadorController : ControllerBase
    {
        private readonly IEncurtadorRepository _encurtadorRepository;

        public EncurtadorController(IEncurtadorRepository encurtadorRepository)
        {
            _encurtadorRepository = encurtadorRepository;
        }

        [HttpPost("encurtadores")]
        public ActionResult<EncurtadorModel> CriarUrlEncurtada([FromBody] CriarUrlRequest request)
        {
            if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
            {
                return BadRequest("Informe uma URL absoluta válida.");
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var encurtador = _encurtadorRepository.CriarUrlEncurtada(request.Url, baseUrl);

            return Created(encurtador.UrlEncurtada, encurtador);
        }

        [HttpGet("{id:length(6)}")]
        public IActionResult GetEncurtadorById(string id)
        {
            var urlOriginal = _encurtadorRepository.GetEncurtadorById(id);

            if (string.IsNullOrWhiteSpace(urlOriginal))
            {
                return NotFound("URL encurtada não encontrada.");
            }

            return RedirectPermanent(urlOriginal);
        }

        [HttpGet("encurtadores")]
        public ActionResult<List<EncurtadorModel>> GetEncurtadores()
        {
            return Ok(_encurtadorRepository.GetEncurtadores());
        }
    }
}
