using System.ComponentModel.DataAnnotations;

namespace PROIECT_MEDII.Models
{
    public class Review
    {
        public int ID { get; set; }

        [Required]
        [Range(1, 5)]
        [Display(Name = "Rating (1–5)")]
        public int Rating { get; set; }

        [StringLength(500)]
        [Display(Name = "Comentariu")]
        public string? Comentariu { get; set; }

        [Required]
        public int ProgramareID { get; set; }
        public Programare? Programare { get; set; }
    }
}
