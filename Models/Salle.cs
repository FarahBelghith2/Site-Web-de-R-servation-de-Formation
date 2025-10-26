using System.ComponentModel.DataAnnotations;

namespace csWorkshop4.Models
{
    public class Salle
    {
        public int ID { get; set; }

        [Required]
        public string Nom { get; set; } = default!;

        [Display(Name = "Capacité")]
        public int Capacite { get; set; }

        public ICollection<Formation> Formations { get; set; } = new List<Formation>();
    }
}
