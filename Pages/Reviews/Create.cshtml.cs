using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROIECT_MEDII.Data;
using PROIECT_MEDII.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROIECT_MEDII.Pages.Reviews
{
    public class CreateModel : PageModel
    {
        private readonly PROIECT_MEDII.Data.PROIECT_MEDIIContext _context;

        public CreateModel(PROIECT_MEDII.Data.PROIECT_MEDIIContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["ProgramareID"] = new SelectList(
                _context.Programare
                    .Include(p => p.Client)
                    .Include(p => p.Serviciu)
                    .Select(p => new
                    {
                        p.ID,
                        Afisare = "Programare #" + p.ID + " - " + p.Client.Nume + " (" + p.Serviciu.Denumire + ")"
                    }),
                "ID",
                "Afisare"
            );
            return Page();
        }



        [BindProperty]
        public Review Review { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            var programare = await _context.Programare
                .FirstOrDefaultAsync(p => p.ID == Review.ProgramareID);

            if (programare == null)
            {
                ModelState.AddModelError("", "Programarea selectată nu există.");
            }
            else
            {
                if (programare.DataProgramare.Date >= DateTime.Today)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Poți lăsa un review doar după ce programarea a avut loc."
                    );

                }
            }

            if (!ModelState.IsValid)
            {
                ViewData["ProgramareID"] = new SelectList(
                    _context.Programare
                        .Include(p => p.Client)
                        .Include(p => p.Serviciu)
                        .Select(p => new
                        {
                            p.ID,
                            Afisare = "Programare #" + p.ID + " - " +
                                      p.Client.Nume + " (" + p.Serviciu.Denumire + ")"
                        }),
                    "ID",
                    "Afisare"
                );

                return Page();
            }

            _context.Review.Add(Review);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
