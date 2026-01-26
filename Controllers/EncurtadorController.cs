using EncurtadorDeURL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EncurtadorDeURL.Controllers
{
    public class EncurtadorController : Controller
    {
        private readonly IEncurtadorRepository _encurtadorRepository;

        public EncurtadorController(IEncurtadorRepository encurtadorRepository)
        {
            _encurtadorRepository = encurtadorRepository;
        }

        [HttpPost]
        [Route("CriarUrlEncurtada")]
        public IActionResult CriarUrlEncurtada([FromForm] string url)
        {
            _encurtadorRepository.CriarUrlEncurtada(url);
            return Ok("URL encurtada criada com sucesso.");
        }

        [HttpGet("{id}")]        
        public ActionResult GetEncurtadorById(string id)
        {
            var urlOriginal = _encurtadorRepository.GetEncurtadorById(id);
            Console.WriteLine(urlOriginal);

            return RedirectPermanent(urlOriginal);
        }

        [HttpGet]
        [Route("GetEncurtadores")]
        public IActionResult GetEncurtadores()
        {
            return Ok(_encurtadorRepository.GetEncurtadores());
        }
    }
}
