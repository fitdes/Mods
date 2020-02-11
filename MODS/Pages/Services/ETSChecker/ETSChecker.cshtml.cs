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
        //[Required]
        public IFormFile ETSTimelineFile { get; set; }
        [BindProperty]
        public string cellLoc { get; set; }

        public JsonResult OnPostLoad()
        {
            MemoryStream s = ETS.autoGetTimeline();
            
            if (s != null)
            {
                byte[] arr = s.ToArray();
                HttpContext.Session.SetObject("autoTimelineStream", arr);
                s.Dispose();
                return new JsonResult("Success");
            }
            else
            {
                return new JsonResult("Fail");
            }
        }

        public JsonResult OnPostSubmit()
        {
            //if (!ModelState.IsValid)
            //{
            //    return new JsonResult(JsonConvert.SerializeObject(""));
            //}
            //HttpContext.Session.SetString("chosenCell", cellLoc);
            if (currentAlarmsFile == null)
            {
                return new JsonResult(JsonConvert.SerializeObject("NoCurrent"));
            }

            DataSet etsDS;
            string fileName = string.Empty;
            using (Stream timelineStream = new MemoryStream())
            {
                if (ETSTimelineFile == null)
                {
                    byte[] arr = HttpContext.Session.GetObject<byte[]>("autoTimelineStream");
                    if (arr != null)
                    {
                        fileName = "Current ETS's_Timeline.xlsx";
                        Stream stream = new MemoryStream(arr);
                        stream.CopyTo(timelineStream);
                        stream.Dispose();
                    }
                    else
                    {
                        return new JsonResult(JsonConvert.SerializeObject("NoTimeline"));
                    }
                    
                }
                else
                {
                    fileName = ETSTimelineFile.FileName;
                    ETSTimelineFile.CopyTo(timelineStream);
                }
                
                IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(timelineStream);      //Convert input ETS/timeline to dataset
                etsDS = excelReader.AsDataSet();
            }
            List<List<string>> listedETS = ETS.getETS(fileName, etsDS, cellLoc);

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
                byte[] arr = currentStream.ToArray();
                HttpContext.Session.SetObject("currentAlarmsStream", arr);
            }
            
            string cellLocation = Regex.Replace(cellLoc, @"(?<=Cell)0", "");
            DataTable currentDT = ExcelDataUtils.getSheetDT(cellLocation, currentDS);
            bool isPuma = new List<string> { "Cell1", "Cell2", "Cell9", "Cell10" }.Contains(cellLocation);

            (List<List<string>> currentAlarms, List<List<string>> currentAlarmsCR) = DStoLists.readCurrentAlarms(currentDT, cellLocation, isPuma);

            if (currentAlarms.Count() == 0)
            {
                return new JsonResult(JsonConvert.SerializeObject("InvalidCurrent"));
                //Invalid current alarms
            }
            
            List<comparedAlarmsData> comparedAlarms = new List<comparedAlarmsData>();
            List<extraAlarmsData> extraAlarms = new List<extraAlarmsData>();
            (comparedAlarms, extraAlarms) = CompareAlarms.compare(currentAlarms, currentAlarmsCR, listedETS, isPuma);
            List<object> list = new List<object> { comparedAlarms, extraAlarms };
            return new JsonResult(JsonConvert.SerializeObject(list));
        }

        public JsonResult OnPostSave()
        {
            byte[] arr = HttpContext.Session.GetObject<byte[]>("currentAlarmsStream");

            //StringBuilder sb = new StringBuilder();
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    sb.AppendFormat("{0}0x{1:X2}", (i == 0 ? "" : ", "), arr[i]);
            //}

            //string list = sb.ToString();
            ////return new JsonResult(list);

            //string csv = BitConverter.ToString(arr);
            //return new JsonResult(csv);
            if (arr == null)
            {
                return new JsonResult("noData");
                //return new FileStreamResult(new MemoryStream(), "application/vnd.openxmlformatsofficedocument.spreadsheetml.sheet");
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
            string filePath = @"C:\TestEngineering";
            //string filePath = $@"\\itc.global.mahle\nh-group\Build & Test\10 Test Engineering\17. Test Bed Work Instructions\Testbed Work Instruction\Alarm Checker\Current Alarms\{year}\{month}";
            string fullFilePath = $@"{filePath}\TestCell_Alarms_{date}.xlsx";
            Directory.CreateDirectory(filePath);
            FileStream file = new FileStream(fullFilePath, FileMode.Create, FileAccess.Write);

            ms.WriteTo(file);
            file.Close();
            ms.Close();
            return new JsonResult("Success");
            //return File(ms, "application/vnd.openxmlformatsofficedocument.spreadsheetml.sheet", "test.xlsx");
            //return new FileStreamResult(ms, "application/vnd.openxmlformatsofficedocument.spreadsheetml.sheet");
        }

    }
}