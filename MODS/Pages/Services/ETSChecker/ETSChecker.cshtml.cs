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
using Newtonsoft.Json;
using Microsoft.Extensions.FileProviders;
using System.Text.RegularExpressions;
using UtilitiesExtensionsLib.Extensions;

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
        public JsonResult OnPostSubmit()
        {
            //var file = Request.Form.Files[0];
            if (!ModelState.IsValid)
            {
                return new JsonResult("");
            }

            DataSet etsDS;
            using (MemoryStream timelineStream = new MemoryStream())
            {
                ETSTimelineFile.CopyTo(timelineStream);
                IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(timelineStream);      //Convert input ETS/timeline to dataset
                etsDS = excelReader.AsDataSet();                       
            }
            List<List<string>> listedETS = ETS.getETS(ETSTimelineFile, etsDS, cellLoc);

            if (listedETS.Count() == 0)
            {
                return new JsonResult(JsonConvert.SerializeObject("InvalidETS"));
                //Invalid ETS
            }

            DataSet currentDS;
            using (MemoryStream currentStream = new MemoryStream())
            {
                currentAlarmsFile.CopyTo(currentStream);
                IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(currentStream);      //Convert input current alarms to dataset
                currentDS = excelReader.AsDataSet();
            }
            (List<List<string>> currentAlarms, List<List<string>> currentAlarmsCR) = DStoLists.readCurrentAlarms(currentDS, cellLoc);

            if (currentAlarms.Count() == 0)
            {
                return new JsonResult(JsonConvert.SerializeObject("InvalidCurrent"));
                //Invalid current alarms
            }

            List<comparedAlarmsData> comparedAlarms = new List<comparedAlarmsData>();
            List<extraAlarmsData> extraAlarms = new List<extraAlarmsData>();
            (comparedAlarms, extraAlarms) = CompareAlarms.compare(currentAlarms, currentAlarmsCR, listedETS);
            List<object> list = new List<object> { comparedAlarms, extraAlarms };
            return new JsonResult(JsonConvert.SerializeObject(list));
        }

    }
}