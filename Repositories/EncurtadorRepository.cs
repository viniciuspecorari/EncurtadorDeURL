using EncurtadorDeURL.Context;
using EncurtadorDeURL.Interfaces;
using EncurtadorDeURL.Models;

namespace EncurtadorDeURL.Repositories
{
    public class EncurtadorRepository : IEncurtadorRepository
    {
        private readonly ILogger<EncurtadorRepository> _logger;
        private readonly AppDbContext _context;

        public EncurtadorRepository(ILogger<EncurtadorRepository> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public EncurtadorModel CriarUrlEncurtada(string url, string baseUrl)
        {
            string redirectId;

            do
            {
                redirectId = Guid.NewGuid().ToString("N")[..6];
            }
            while (_context.Encurtadores.Any(e => e.RedirectId == redirectId));

            var encurtar = new EncurtadorModel
            {
                RedirectId = redirectId,
                UrlOriginal = url,
                UrlEncurtada = $"{baseUrl}/{redirectId}"
            };

            _context.Encurtadores.Add(encurtar);
            _context.SaveChanges();

            _logger.LogInformation("URL encurtada criada para {UrlOriginal} com o código {RedirectId}.", url, redirectId);

            return encurtar;
        }

        public string? GetEncurtadorById(string id)
        {
            return _context.Encurtadores
                .Where(e => e.RedirectId == id)
                .Select(e => e.UrlOriginal)
                .FirstOrDefault();
        }

        public List<EncurtadorModel> GetEncurtadores()
        {
            return _context.Encurtadores
                .OrderByDescending(item => item.Id)
                .ToList();
        }
    }
}
