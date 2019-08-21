using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.FormsTablesLib;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestCellChangelogUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace MODS.Pages.Services.TestCellRecord
{
    [BindProperties]
    public class TestCellRecordFormModel : PageModel
    {
        //cell changelog
        public TestCellChangelog cellChangelog { get; set; }
        public TestCellChangelogPID cellChangelogPID { get; set; }

        public void OnGet()
        {

        }

        public void SaveData()
        {
            using (TestEngContext context = new TestEngContext())
            {
                //engineer name
                string[] name = cellChangelog.Engineer.Split(new[] { ' ' }, 2);
                int? pidId = null;
                int locationId = context.LocationType
                    .Where(x => x.LocationType1 == cellChangelog.Testcell)
                    .Single()
                    .LocationTypeId;
                int[] pumaArray = { 1, 2, 9, 10, 13 };
                //PID values if used
                if (context.WorkType
                    .Where(x => x.WorkType1 == cellChangelog.WorkType)
                    .Single()
                    .WorkTypeId == 1)
                {
                    Pid pid = new Pid
                    {
                        Proportional = cellChangelogPID.pidP,
                        Integral = cellChangelogPID.pidI,
                        Derivative = cellChangelogPID.pidD
                    };
                    // if Puma
                    if (pumaArray.Contains(locationId))
                    {
                        pid.DerivativeT = cellChangelogPID.pidT1;
                        pid.XMin1 = cellChangelogPID.xMin1;
                        pid.XMax1 = cellChangelogPID.xMax1;
                        pid.YMin1 = cellChangelogPID.yMin1;
                        pid.YMax1 = cellChangelogPID.yMax1;
                        pid.XMin2 = cellChangelogPID.xMin2;
                        pid.XMax2 = cellChangelogPID.xMax2;
                        pid.YMin2 = cellChangelogPID.yMin2;
                        pid.YMax2 = cellChangelogPID.yMax2;
                        pid.PidPswitchId = context.PidSwitch
                    .Where(x => x.PidSwitch1 == cellChangelogPID.pSwitch)
                    .Single()
                    .PidSwitchId;
                        pid.PidDswitchId = context.PidSwitch
                    .Where(x => x.PidSwitch1 == cellChangelogPID.dSwitch)
                    .Single()
                    .PidSwitchId;
                    }
                    context.Pid.Add(pid);
                    context.SaveChanges();
                    pidId = pid.PidId;
                }

                CellChangelog cellChangelogSubmit = new CellChangelog
                {
                    LocationTypeId = locationId,
                    EmployeeId = context.Employees
                    .Where(x => x.FirstName == name[0] && x.LastName == name[1])
                    .Single().
                    EmployeeId,
                    WorkTypeId = context.WorkType
                    .Where(x => x.WorkType1 == cellChangelog.WorkType)
                    .Single()
                    .WorkTypeId,
                    CellItemId = context.CellItem
                    .Where(x => x.CellItem1 == cellChangelog.Item)
                    .Single()
                    .CellItemId,
                    CellActivityId = context.CellActivity
                    .Where(x => x.CellActivity1 == cellChangelog.Activity)
                    .Single()
                    .CellActivityId,
                    Time = DateTime.Now,
                    Description = cellChangelog.Description,
                    PidId = pidId
                };
                context.CellChangelog.Add(cellChangelogSubmit);
                context.SaveChanges();
            }
        }

        //conditional dropdowns and autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }



        //form submission handler
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data
                SaveData();
                //session variables for form submission page
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Test Cell Changelog Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Test Cell:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Work Area:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, cellChangelog.Testcell);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, cellChangelog.WorkType);
                HttpContext.Session.SetString(GlobalSessionNames.page, "/Services/TestCellRecord/TestCellRecordForm");
                //redirect
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
}