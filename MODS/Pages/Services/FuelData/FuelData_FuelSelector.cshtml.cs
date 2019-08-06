using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MODS.Utils.TestEngDb;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_FuelSelectorModel : PageModel
    {
        private readonly MODS.Utils.TestEngDb.TestEngContext _context;

        public FuelData_FuelSelectorModel(MODS.Utils.TestEngDb.TestEngContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["TankTypeId"] = new SelectList(_context.TankType, "TankTypeId", "TankType1");
            return Page();
        }

        [BindProperty]
        public FuelType FuelType { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.FuelType.Add(FuelType);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                return new RedirectResult("/Services/FuelData/FuelDataViewForm");
            }
            else
            {
                return Page();
            }
        }


    }
}