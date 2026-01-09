using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PROIECT_MEDII.Data;
using PROIECT_MEDII.Models;

namespace PROIECT_MEDII.Pages.Programari
{
    public class IndexModel : PageModel
    {
        private readonly PROIECT_MEDII.Data.PROIECT_MEDIIContext _context;

        public IndexModel(PROIECT_MEDII.Data.PROIECT_MEDIIContext context)
        {
            _context = context;
        }

        public IList<Programare> Programare { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Programare = await _context.Programare
                .Include(p => p.Angajat)
                .Include(p => p.Client)
                .Include(p => p.Serviciu).ToListAsync();
        }
    }
}
