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
        public InternalTestCellChangelog _cellChangelog { get; set; }

        public InternalTestCellChangelogPID _cellChangelogPID { get; set; }

        public InternalTestCellChangelogController _cellChangelogController { get; set; }

        public NormNames _normNames { get; set; }

        public void OnGet()
        {

        }

        public void SaveData()
        {
            using (TestEngContext context = new TestEngContext())
            {
                string[] name = _cellChangelog.Engineer.Split(new[] { ' ' }, 2);

                int locationId = context.LocationType
                .Where(x => x.LocationType1 == _cellChangelog.Testcell)
                .Single()
                .LocationTypeId;

                int[] pumaArray = { 1, 2, 9, 10, 13 };
                bool isPuma = pumaArray.Contains(locationId) ? true : false;

                int? cellChangePIDId = null;
                int? cellChangeChannelsId = null;
                int tableId;

                int cellWorkTypeId = context.WorkType
                .Where(x => x.WorkType1 == _cellChangelog.WorkType)
                .Single()
                .WorkTypeId;

                //Specific details if available
                if (context.CellWorkType
                .Where(x => x.CellWorkType1 == _cellChangelog.WorkType)
                .Single()
                .CellWorkTypeId == 1) // 1 = CellWorkTypeId SQL entry ID for PID modification
                {
                    cellChangePIDId = SubmitEFTable.PID(_cellChangelogPID, context, isPuma);
                }
                else if (context.CellComponent
                .Where(x => x.CellComponent1 == _cellChangelog.Component && x.CellWorkTypeId == cellWorkTypeId)
                .FirstOrDefault()
                .CellComponentId == 14) // 14 == CellComponentId1 SQL entry ID for Cell Controller modification                
                {
                    int channelTypeId = context.ChannelTypes
                        .Where(x => x.ChannelTypes1 == _cellChangelogController.ChannelType)
                        .Single()
                        .ChannelTypesId;

                    // Pass string from userform dd and text box (may be null)
                    (cellChangeChannelsId, tableId) = SubmitEFTable.Channels(context, _cellChangelogController.ChannelName, _cellChangelogController.NewChannelName, _cellChangelogController.ChannelNumber, channelTypeId);

                    // indicates name exists if table != 0
                    if (tableId == 1)
                    {
                        HttpContext.Session.SetString(FormSubmitSessionNames.minorError, "Mahle channel name already exists - new channel not added.");
                    }
                    else if (tableId == 2)
                    {
                        HttpContext.Session.SetString(FormSubmitSessionNames.minorError, "Channel name already exists - new channel not added.");
                    }
                    else if (tableId == -1)
                    {
                        HttpContext.Session.SetString(FormSubmitSessionNames.minorError, "Error adding new channel, please contact admins.");
                    }
                }

                // submit change with available details
                CellChangelogV3 cellChangelog = new CellChangelogV3
                {
                    LocationTypeId = locationId,
                    EmployeeId = context.Employees
                .Where(x => x.FirstName == name[0] && x.LastName == name[1])
                .Single()
                .EmployeeId,
                    CellWorkTypeId = cellWorkTypeId,
                    CellComponentId = context.CellComponent
                .Where(x => x.CellComponent1 == _cellChangelog.Component && x.CellWorkTypeId == cellWorkTypeId)
                .Single()
                .CellComponentId,
                    CellActivityId = context.CellActivity
                .Where(x => x.CellActivity1 == _cellChangelog.Activity)
                .Single()
                .CellActivityId,
                    Time = DateTime.Now,
                    Description = _cellChangelog.Description,
                    CellChangePidid = cellChangePIDId,
                    CellChangeChannelsId = cellChangeChannelsId
                };
                context.CellChangelogV3.Add(cellChangelog);
                context.SaveChanges();
            }
        }

        //conditional dropdowns and autofills --> AJAX
        public JsonResult OnPostAJAX(string type, string target, string condition1, string condition2, string condition3, int componentNo, int maxComponentNo)
        {
            return FormInputs.FormInputsMain(type, target, condition1, condition2, condition3, componentNo, maxComponentNo);
        }

        public IActionResult OnPostIsNorm(string chanName)
        {
            if (chanName != "Other: Add Channel")
            {
                using (TestEngContext context = new TestEngContext())
                {
                    return new JsonResult(context.NormNames
                    .Any(x => x.NormName == chanName));
                }
            }
            else
            {
                return new JsonResult("other");
            }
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
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, _cellChangelog.Testcell);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, _cellChangelog.WorkType);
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