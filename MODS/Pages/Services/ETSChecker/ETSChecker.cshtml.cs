using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.IO;
using ExcelDataReader;
using System.Data;

namespace MODS.Pages.Services.ETSChecker
{
    public class ETSCheckerModel : PageModel
    {
        [BindProperty]
        [Required]
        public IFormFile currentAlarmsFile { get; set; }
        [BindProperty]
        [Required]
        public IFormFile ETSTimelineFile { get; set; }
        public void OnGet()
        {

        }
        public IActionResult OnPostSubmit()
        {
            DataSet ds;
            if (ModelState.IsValid)
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    currentAlarmsFile.CopyTo(stream);
                    IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    ds = excelReader.AsDataSet();
                }
            }
            return Page();
        }
    }
}