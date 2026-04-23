using System.ComponentModel.DataAnnotations;

namespace TpEntity.Models
{
    public class Vol
    {
        public int id { get; set; }
        [Required]
        public DateOnly jour { get; set; }
        [Required]
        public DateTime heureDep { get; set; }
        [Required]
        public DateTime heurArr { get; set; }
        [Required]
        public string villeDep { get; set; }
        [Required]
        public string villeArr { get; set; }

        public int? PiloteID { get; set; }
        public Pilote? pilote { get; set; }

        public int? avionId { get; set; }
        public Avion? avion {get; set;}
    }
}
