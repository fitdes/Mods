using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;


namespace MODS.Pages.Services.Projects
{
    [BindProperties]
    public class Projects_MainMenu : PageModel
    {
        //project/engine selection
        public Project pro { get; set; }
        public Eng eng { get; set; }

        //on pressing "create new form" button
        public IActionResult OnPostCreate()
        {
            if (ModelState.IsValid)
            {
                //set formtype to new
                return new RedirectResult("/Services/EngineConfiguration/EngineConfigurationForm/new/0");
            }
            else
            {
                return Page();
            }
        }

        // conditional dropdowns and autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            //TestEngContext context = new TestEngContext();
            //string[] projectCode = condition1.Split(new[] { ' ' }, 2);
            //string query = context.Eng.Where(x => x.Project.ProjectCode == projectCode[0].Trim() && x.Project.EngineType == projectCode[1].Trim())
            //    .Select(x => x.EngNumb).Distinct().ToList();

            if (condition2 != null)
            {
                string[] _tempSplit = condition2.Split(" ");
                condition2 = _tempSplit[_tempSplit.Length - 1];
            }
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }

        public JsonResult OnPostGetTable(string tableName, string filter = null)
        {
            // Get desired columns and table name from tableName argument then get array of data from database
            var tableData = TableBuildSimple.JsonResult(tableName, filter);

            return new JsonResult(tableData);
        }

        //table builder function
        //public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType)
        //{
        //    string html = null, display = null;
        //    if (values[0] != null)
        //    {
        //        //testRecord specific --> get engId from engNumb for query
        //        column = "EngId";
        //        using (TestEngContext context = new TestEngContext())
        //        {
        //            // account for more than one entry of the same engine #
        //            //values[0] = context.Eng
        //            //    .Where(x => x.EngNumb == values[0])
        //            //    .OrderBy(x => x.EngUpdated)
        //            //    .Last()
        //            //    .EngId.ToString();
        //        }
        //        //continue as normal
        //        (html, display) = TableBuild.Build("TestRecord", "Test Records Only", "filter", "default", values);
        //    }
        //    return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        //}
    }
}
