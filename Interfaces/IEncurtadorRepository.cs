using EncurtadorDeURL.Models;

namespace EncurtadorDeURL.Interfaces
{
    public interface IEncurtadorRepository
    {
        public void CriarUrlEncurtada(string url);
        public string? GetEncurtadorById(string id);
        public List<EncurtadorModel> GetEncurtadores();
    }
}
