using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PROIECT_MEDII.Data;
using PROIECT_MEDII.Models;

namespace PROIECT_MEDII.Pages.Reviews
{
    public class DetailsModel : PageModel
    {
        private readonly PROIECT_MEDII.Data.PROIECT_MEDIIContext _context;

        public DetailsModel(PROIECT_MEDII.Data.PROIECT_MEDIIContext context)
        {
            _context = context;
        }

        public Review Review { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Review.FirstOrDefaultAsync(m => m.ID == id);
            if (review == null)
            {
                return NotFound();
            }
            else
            {
                Review = review;
            }
            return Page();
        }
    }
}
