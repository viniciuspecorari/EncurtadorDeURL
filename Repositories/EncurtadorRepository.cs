using EncurtadorDeURL.Context;
using EncurtadorDeURL.Interfaces;
using EncurtadorDeURL.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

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

        public void CriarUrlEncurtada(string url)
        {
            var redirectId = Guid.NewGuid().ToString().Substring(0, 6);

            var encurtar = new EncurtadorModel
            {
                RedirectId = redirectId,
                UrlOriginal = url,
                UrlEncurtada = $"http://localhost:5091/{redirectId}"
            };

            _context.Encurtadores.AddAsync(encurtar);
            _context.SaveChangesAsync();
        }

        public string? GetEncurtadorById(string id)
        {
            return _context.Encurtadores.Where(e => e.RedirectId == id).Select(e => e.UrlOriginal).FirstOrDefault();
        }

        public List<EncurtadorModel> GetEncurtadores()
        {
            return _context.Encurtadores.ToList();
        }
    }
}
