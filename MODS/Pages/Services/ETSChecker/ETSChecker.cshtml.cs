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
using MODS.Utils.ETSCheckerUtils;
using Microsoft.Extensions.FileProviders;
using System.Text.RegularExpressions;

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
        [BindProperty]
        public string cellLoc { get; set; }
        public void OnGet()
        {
            
        }
        public void OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                DataSet etsDS;
                using (MemoryStream timelineStream = new MemoryStream())
                {
                    ETSTimelineFile.CopyTo(timelineStream);
                    IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(timelineStream);      //Convert input ETS/timeline to dataset
                    etsDS = excelReader.AsDataSet();                       
                }
                List<List<string>> listedETS = ETS.getETS(ETSTimelineFile, etsDS, cellLoc);

                DataSet currentDS;
                using (MemoryStream currentStream = new MemoryStream())
                {
                    currentAlarmsFile.CopyTo(currentStream);
                    IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(currentStream);      //Convert input current alarms to dataset
                    currentDS = excelReader.AsDataSet();
                }
                List<List<string>> currentAlarms = DStoLists.readCurrentAlarms(currentDS, cellLoc);
            }
        }
    }
}