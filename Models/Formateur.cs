using System.ComponentModel.DataAnnotations;

namespace csWorkshop4.Models
{
    public class Formateur
    {
        public int ID { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public ICollection<Formation> Formations { get; set; } = new List<Formation>();
    }
}
