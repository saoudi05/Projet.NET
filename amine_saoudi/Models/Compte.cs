using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace amine_saoudi.Models
{
    public class Compte
    {
        public int Id { get; set; }

        [Display(Name = "Date de création")]
        [DataType(DataType.Date)]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le solde est obligatoire")]
        [Display(Name = "Solde")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Solde { get; set; }

        [Display(Name = "Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }
    }
}
