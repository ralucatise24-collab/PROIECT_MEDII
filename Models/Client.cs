using System.ComponentModel.DataAnnotations;

namespace PROIECT_MEDII.Models
{
    public class Client
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nume { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(15)]
        public string Telefon { get; set; }
    }
}
