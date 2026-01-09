using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PROIECT_MEDII.Data;
using PROIECT_MEDII.Models;
using Microsoft.AspNetCore.Authorization;

namespace PROIECT_MEDII.Pages.Angajati
{
    [Authorize(Roles = "Admin")]

    public class CreateModel : PageModel
    {
        private readonly PROIECT_MEDII.Data.PROIECT_MEDIIContext _context;

        public CreateModel(PROIECT_MEDII.Data.PROIECT_MEDIIContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Angajat Angajat { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Angajat.Add(Angajat);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
