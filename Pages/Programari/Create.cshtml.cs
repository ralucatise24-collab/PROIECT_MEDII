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


namespace PROIECT_MEDII.Pages.Programari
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
        ViewData["AngajatID"] = new SelectList(_context.Angajat, "ID", "Nume");
        ViewData["ClientID"] = new SelectList(_context.Client, "ID", "Nume");
        ViewData["ServiciuID"] = new SelectList(_context.Serviciu, "ID", "Denumire");
            return Page();
        }

        [BindProperty]
        public Programare Programare { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ClientID"] = new SelectList(_context.Client, "ID", "Nume");
                ViewData["AngajatID"] = new SelectList(_context.Angajat, "ID", "Nume");
                ViewData["ServiciuID"] = new SelectList(_context.Serviciu, "ID", "Denumire");
                return Page();
            }

            _context.Programare.Add(Programare);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
