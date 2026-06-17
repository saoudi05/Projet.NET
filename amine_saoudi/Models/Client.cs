using System.ComponentModel.DataAnnotations;

namespace amine_saoudi.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le login est obligatoire")]
        [Display(Name = "Login")]
        public string Log { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = string.Empty;

        public ICollection<Compte> Comptes { get; set; } = new List<Compte>();
    }
}
