using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROIECT_MEDII.Models
{
    public class Serviciu
    {
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Denumire { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        [Range(0.01, 1000)]
        public decimal Pret { get; set; }

        [Range(10, 300)]
        public int DurataMinute { get; set; }
    }
}
