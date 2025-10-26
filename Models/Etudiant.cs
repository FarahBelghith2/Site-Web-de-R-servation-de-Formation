using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace csWorkshop4.Models
{
    public class Etudiant
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Nom complet")]
        public string NomComplet { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Phone]
        public string? Telephone { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime? DateNaissance { get; set; }

        [Display(Name = "Formation")]
        public int? FormationID { get; set; }


        [ForeignKey("FormationID")]
        public virtual Formation? Formation { get; set; }
    }
}
