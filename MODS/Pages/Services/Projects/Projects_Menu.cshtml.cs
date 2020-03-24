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
    public class Projects_Menu : PageModel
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

        public IActionResult OnPostTestRecord()
        {


            //HttpContext.Session.SetString(TestRecordSessionNames.engNum, engNum);
            //HttpContext.Session.SetString(TestRecordSessionNames.projCode, project);

            return new RedirectResult("/Services/EngineTestRecord/EngineTestRecordForm");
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

        public JsonResult OnPostGetTable(string tableName, int engId)
        {
            TableParams tableParams = new TableParams
            {
                TableName = tableName.ToLower(),
                EngineId = engId
            };
            List<dynamic> tableData = TableBuildSimple.StandardTable(tableParams);

            return new JsonResult(tableData);
        }

        public void OnPostSetEngProj(string project, string engNum)
        {
            HttpContext.Session.SetString(TestRecordSessionNames.engNum, engNum);
            HttpContext.Session.SetString(TestRecordSessionNames.projCode, project);
        }
    }
}
