using System.ComponentModel.DataAnnotations;

namespace EncurtadorDeURL.Models
{
    public class CriarUrlRequest
    {
        [Required]
        [Url]
        public required string Url { get; set; }
    }
}
