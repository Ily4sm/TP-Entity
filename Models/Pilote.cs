using System.ComponentModel.DataAnnotations;

namespace TpEntity.Models
{
    public class Pilote
    {
        public int ID { get; set; }
        public int nump { get; set; }
        [Required]
        public string nom { get; set; }
        public string tel { get; set; }
        public int code_postale { get; set; }
        public string ville { get; set; }
        public float salaire { get; set; }

        public List<Vol> vols { get; set; }
    }
}
