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

                int? cellChangePIDId;
                int? cellChangeChannelsId;

                //int channelNameId;

                //Specific details if available
                if (context.CellWorkType
                .Where(x => x.CellWorkType1 == _cellChangelog.WorkType)
                .Single()
                .CellWorkTypeId == 1) // 1 = CellWorkTypeId SQL entry ID for PID modification
                {
                    cellChangePIDId = SubmitEFTable.SubmitPIDValues(_cellChangelogPID, context, isPuma);
                }
                else if (context.CellComponent
                .Where(x => x.CellComponent1 == _cellChangelog.Component)
                .Single()
                .CellComponentId == 14) // 14 == CellComponentId1 SQL entry ID for Cell Controller modification                
                {
                    (cellChangeChannelsId, int tableId) = SubmitEFTable.NewChannelName(context, _cellChangelogController.ChannelName, _cellChangelogController.NewChannelName);

                    if (tableId == 1)
                    {
                        HttpContext.Session.SetString(FormSubmitSessionNames.minorError, "Mahle channel name already exists - new channel not added.");
                    }
                    else if (tableId == 2)
                    {
                        HttpContext.Session.SetString(FormSubmitSessionNames.minorError, "Channel name already exists - new channel not added.");
                    }
                    else
                    {

                    }
                    if (channelNameId > 0)
                    {
                        int channelTypeId = context.ChannelTypes
                        .Where(x => x.ChannelTypes1 == _cellChangelogController.ChannelType)
                        .Single()
                        .ChannelTypesId;

                        int channelsId = SubmitEFTable.SubmitChannel(context, channelNameId, _cellChangelogController.ChannelNumber, channelTypeId);

                        //todo cellChangeId = SubmitEFTable.SubmitControllerValues(context, channelsId);
                    }
                }
                else
                {
                    // Unspecific cell change
                    //todo cellChangeId = SubmitEFTable.GetCellChangeId(context, 1);
                }
                CellChangelogV3 cellChangelog = new CellChangelogV3
                {
                    LocationTypeId = locationId,
                    EmployeeId = context.Employees
                .Where(x => x.FirstName == name[0] && x.LastName == name[1])
                .Single()
                .EmployeeId,
                    CellWorkTypeId = context.WorkType
                .Where(x => x.WorkType1 == _cellChangelog.WorkType)
                .Single()
                .WorkTypeId,
                    CellComponentId = context.CellItem
                .Where(x => x.CellItem1 == _cellChangelog.Component)
                .Single()
                .CellItemId,
                    CellActivityId = context.CellActivity
                .Where(x => x.CellActivity1 == _cellChangelog.Activity)
                .Single()
                .CellActivityId,
                    Time = DateTime.Now,
                    Description = _cellChangelog.Description//,
                                                            //CellChangeId = cellChangeId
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