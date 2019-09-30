using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using MODS.Utils.TestEngDb;

namespace MODS.Pages.Services.Testing
{

    public class FeatureTestsModel : PageModel
    {

        private readonly TestEngContext _context = new TestEngContext();

        public void OnGet()
        {
            //   ChartLinqQueries.GetResidencyData(_context, "7", "30");
        }

        public IActionResult OnPostSubmit()
        {

            ChartLinqQueries.GetResidencyData(_context, "7", "30");
            return Page();
        }
    }
}