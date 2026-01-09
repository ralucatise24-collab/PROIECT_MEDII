using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PROIECT_MEDII.Models;

namespace PROIECT_MEDII.Data
{
    public class PROIECT_MEDIIContext : DbContext
    {
        public PROIECT_MEDIIContext (DbContextOptions<PROIECT_MEDIIContext> options)
            : base(options)
        {
        }

        public DbSet<PROIECT_MEDII.Models.Client> Client { get; set; } = default!;
        public DbSet<PROIECT_MEDII.Models.Angajat> Angajat { get; set; } = default!;
        public DbSet<PROIECT_MEDII.Models.Serviciu> Serviciu { get; set; } = default!;
        public DbSet<Programare> Programare { get; set; }
        public DbSet<Review> Review { get; set; }


    }
}
