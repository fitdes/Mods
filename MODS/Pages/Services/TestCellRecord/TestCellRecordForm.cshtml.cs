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
        public InternalTestCellChangelog cellChangelog { get; set; }

        public InternalTestCellChangelogPID cellChangelogPID { get; set; }

        public InternalTestCellChangelogController cellChangelogController { get; set; }

        public InternalTestCellChangelogChannelName cellChangelogChannelName { get; set; }

        public void OnGet()
        {

        }

        public void SaveData()
        {
            using (TestEngContext context = new TestEngContext())
            {
                int cellChangeId = 0;

                string[] name = cellChangelog.Engineer.Split(new[] { ' ' }, 2);

                int locationId = context.LocationType
                    .Where(x => x.LocationType1 == cellChangelog.Testcell)
                    .Single()
                    .LocationTypeId;

                int[] pumaArray = { 1, 2, 9, 10, 13 };
                bool isPuma = pumaArray.Contains(locationId) ? true : false;

                // submit channel name into database if doesn't exist
                if (cellChangelogController.NewChannelName != null)
                {
                    if (!context.ChannelName
                        .Any(x => x.ChannelName1 == cellChangelogController.NewChannelName))
                    {
                        ChannelName channelName = new ChannelName
                        {
                            ChannelName1 = cellChangelogController.NewChannelName,
                            ChannelNameUpdated = DateTime.Now
                        };
                        if (isPuma)
                        {
                            channelName.NormName = cellChangelogController.isNorm;
                        }
                    }
                    else
                    {
                        HttpContext.Session.SetString(FormSubmitSessionNames.minorError, "Channel name already exists - new channel not added. For channel modifications please use the channel edit service.");
                    }
                }

                //Specific details if available
                if (context.CellWorkType
                    .Where(x => x.CellWorkType1 == cellChangelog.WorkType)
                    .Single()
                    .CellWorkTypeId == 1)
                {
                    cellChangeId = SubmitEFTable.SubmitPIDValues(cellChangelogPID, context, isPuma);
                }
                else if (context.CellComponentId
                    .Where(x => x.CellComponent == cellChangelog.Component)
                    .Single()
                    .CellComponentId1 == 14)
                {
                    cellChangeId = SubmitEFTable.SubmitControllerValues(cellChangelogController, context, isPuma);
                }
                else
                {
                    cellChangeId = SubmitEFTable.GetCellChangeId(context, 1);
                }

                CellChangelogV3 cellChangelogSubmit = new CellChangelogV3
                {
                    LocationTypeId = locationId,
                    EmployeeId = context.Employees
                    .Where(x => x.FirstName == name[0] && x.LastName == name[1])
                    .Single().
                    EmployeeId,
                    CellWorkTypeId = context.WorkType
                    .Where(x => x.WorkType1 == cellChangelog.WorkType)
                    .Single()
                    .WorkTypeId,
                    CellComponentId = context.CellItem
                    .Where(x => x.CellItem1 == cellChangelog.Component)
                    .Single()
                    .CellItemId,
                    CellActivityId = context.CellActivity
                    .Where(x => x.CellActivity1 == cellChangelog.Activity)
                    .Single()
                    .CellActivityId,
                    Time = DateTime.Now,
                    Description = cellChangelog.Description,
                    CellChangeId = cellChangeId
                };
                context.CellChangelogV3.Add(cellChangelogSubmit);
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