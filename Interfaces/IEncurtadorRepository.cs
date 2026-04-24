using EncurtadorDeURL.Models;

namespace EncurtadorDeURL.Interfaces
{
    public interface IEncurtadorRepository
    {
        public EncurtadorModel CriarUrlEncurtada(string url, string baseUrl);
        public string? GetEncurtadorById(string id);
        public List<EncurtadorModel> GetEncurtadores();
    }
}
