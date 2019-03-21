using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using Microsoft.AspNetCore.Http;

namespace MODS.Pages.Services.FuelData
{
    public class TestingModel : PageModel
    {
        GlobalNames httpObjects = new GlobalNames();

        public string PreviewPdf()
        {
            string html = string.Empty;



            return html;
        }
    }
}