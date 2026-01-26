using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EncurtadorDeURL.Models
{
    public class EncurtadorModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string RedirectId { get; set; }
        public string UrlEncurtada { get; set; }
        public string UrlOriginal { get; set; }
    }
}
