using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EncurtadorDeURL.Models
{
    public class EncurtadorModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public required string RedirectId { get; set; }
        public required string UrlEncurtada { get; set; }
        public required string UrlOriginal { get; set; }
    }
}
