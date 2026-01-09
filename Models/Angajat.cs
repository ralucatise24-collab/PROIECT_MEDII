using System.ComponentModel.DataAnnotations;

namespace PROIECT_MEDII.Models
{
    public class Angajat
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Nume { get; set; }

        [Required]
        [StringLength(50)]
        public string Specializare { get; set; }
    }
}
