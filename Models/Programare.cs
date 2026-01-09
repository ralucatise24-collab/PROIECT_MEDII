using System;
using System.ComponentModel.DataAnnotations;

namespace PROIECT_MEDII.Models
{
    public class Programare
    {
        public int ID { get; set; }

        
        [Required]
        
        [DataType(DataType.Date)]
        [Display(Name = "Data programării")]
        [FutureDate(ErrorMessage = "Data programării nu poate fi în trecut.")]
        public DateTime DataProgramare { get; set; }


        [Required]
        public int ClientID { get; set; }
        public Client? Client { get; set; }

        [Required]
        public int AngajatID { get; set; }
        public Angajat? Angajat { get; set; }

        [Required]
        public int ServiciuID { get; set; }
        public Serviciu? Serviciu { get; set; }
        public ICollection<Review>? Reviews { get; set; }

    }
}
