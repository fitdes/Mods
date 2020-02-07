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
using System.Text;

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
            //HttpContext.Session.SetString("chosenCell", cellLoc);
            DataSet etsDS;
            using (MemoryStream timelineStream = new MemoryStream())
            {
                ETSTimelineFile.CopyTo(timelineStream);
                IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(timelineStream);      //Convert input ETS/timeline to dataset
                etsDS = excelReader.AsDataSet();

            }
            List<List<string>> listedETS = ETS.getETS(ETSTimelineFile, etsDS, cellLoc);
            //return new JsonResult(JsonConvert.SerializeObject(listedETS[0][0]));
            if (listedETS.Count() == 0)
            {
                //return new JsonResult(JsonConvert.SerializeObject(listedETS));
                return new JsonResult(JsonConvert.SerializeObject("InvalidETS"));
                //Invalid ETS
            }

            DataSet currentDS;
            using (MemoryStream currentStream = new MemoryStream())
            {
                currentAlarmsFile.CopyTo(currentStream);
                IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(currentStream);      //Convert input current alarms to dataset
                currentDS = excelReader.AsDataSet();
                byte[] arr = currentStream.ToArray();
                HttpContext.Session.SetObject("currentAlarmsStream", arr);                
            }
            
            string cellLocation = Regex.Replace(cellLoc, @"(?<=Cell)0", "");
            DataTable currentDT = ExcelDataUtils.getSheetDT(cellLocation, currentDS);
            
            (List<List<string>> currentAlarms, List<List<string>> currentAlarmsCR) = DStoLists.readCurrentAlarms(currentDT, cellLocation);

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

        public JsonResult OnPostSave()
        {
            byte[] arr = HttpContext.Session.GetObject<byte[]>("currentAlarmsStream");
            if (arr == null)
            {
                return new JsonResult("noData");
            }
            MemoryStream ms = new MemoryStream(arr);

            Dictionary<int, string> months = new Dictionary<int, string>
            {
                { 1, "JAN" },
                { 2, "FEB" },
                { 3, "MAR" },
                { 4, "APR" },
                { 5, "MAY" },
                { 6, "JUN" },
                { 7, "JUL" },
                { 8, "AUG" },
                { 9, "SEP" },
                { 10, "OCT" },
                { 11, "NOV" },
                { 12, "DEC" }
            };
            string date = DateTime.Now.ToShortDateString();
            date = Regex.Replace(date, @"/", "-");
            string month = months[DateTime.Now.Month];
            string year = DateTime.Now.Year.ToString();
            string filePath = $@"\\itc.global.mahle\nh-group\Build & Test\10 Test Engineering\17. Test Bed Work Instructions\Testbed Work Instruction\Alarm Checker\Current Alarms\{year}\{month}";
            string fullFilePath = $@"{filePath}\TestCell_Alarms_{date}.xlsx";
            Directory.CreateDirectory(filePath);
            FileStream file = new FileStream(fullFilePath, FileMode.Create, FileAccess.Write);
            ms.WriteTo(file);
            file.Close();
            ms.Close();
            return new JsonResult("");
        }

    }
}