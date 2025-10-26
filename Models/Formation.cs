using System.ComponentModel.DataAnnotations;
using csWorkshop4.Models;

namespace csWorkshop4.Models;

public class Formation
{
    public int ID { get; set; }

    [Required]
    public string Nom { get; set; }

    public string? Description { get; set; }

    public int DureeJours { get; set; }

    public decimal Prix { get; set; }

    public int FormateurID { get; set; }

    public int SalleID { get; set; }

    public Formateur? Formateur { get; set; }

    public Salle? Salle { get; set; }
    public ICollection<Etudiant> Etudiants { get; set; } = new List<Etudiant>();

}
