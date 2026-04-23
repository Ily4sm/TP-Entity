namespace TpEntity.Models
{
    public class Avion
    {
        public int id { get; set; }
        public string nom { get; set; }
        public string type { get; set; }
        public int capacite { get; set; }
        public string ville { get; set; }

        public List<Vol> vols { get; set; }
    }
}
