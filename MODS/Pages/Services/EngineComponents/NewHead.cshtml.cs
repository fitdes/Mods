using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace MODS.Pages.Services.EngineComponents
{
    public class NewHeadModel : PageModel
    {
        [BindProperty]
        public HeadData Head_Data { get; set; }
        [BindProperty]
        public List<HeadCyl> Head_Cyl { get; set; } = new List<HeadCyl>();

        public void SaveHead()
        {
            List<SqlColumn> headColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "headSn", Parameterized = true, Value = Head_Data.Serial }
            };
            List<SqlColumn> headMeasColumns = new List<SqlColumn>
            {
                new SqlColumn { Name = "headId", FromVariable = "headId_new" }
            };
            for (int i = 0; i < Head_Data.CylNo; i++)
            {
                headMeasColumns.Add(new SqlColumn { Name = "chamberVol" + (i + 1), Parameterized = true, Value = Head_Cyl[i].Volume.ToString() });
            }
            SqlQueries sql = new SqlQueries();
            string query = SqlQueries.Declare_headId_newHead +
                sql.Insert(headColumns, "head") +
                SqlQueries.Output_headId_newHead +
                sql.Select(headColumns) +
                SqlQueries.End +
                SqlQueries.Select_headId_newHead +
                sql.Insert(headMeasColumns, "headMeas") +
                sql.Select(headMeasColumns) +
                SqlQueries.End;

            using (SqlConnection headCon = new SqlConnection())
            {
                sql.Connect(headCon);
                headColumns.AddRange(headMeasColumns);
                sql.ExecuteVoid(headCon, query, headColumns);
                headCon.Dispose();
            }
        }
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data to sql db
                SaveHead();
                //session
                HttpContext.Session.SetString("submit_service", "Eng. Config.");
                HttpContext.Session.SetString("submit_name", "New Head Form");
                HttpContext.Session.SetString("submit_heading", "Head Serial No:");
                HttpContext.Session.SetString("submit_title", Head_Data.Serial);
                HttpContext.Session.SetString("submit_menu", "/Services/EngineComponents/EngineComponents_MainMenu");
                HttpContext.Session.SetBoolean("submit_newComponent", true);
                //redirect
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }
    }
    public class HeadData
    {
        [Required(ErrorMessage = "Serial Number Required!")]
        public string Serial { get; set; }
        [Required(ErrorMessage = "Cylinder No. Required!")]
        [Range(1, 12, ErrorMessage = "1 \u2264 Cylinder Number \u2264 12")]
        public int CylNo { get; set; }
    }
    public class HeadCyl
    {
        [Required(ErrorMessage = "Cylinder Volume Required!")]
        [RegularExpression(@"^\d+\.\d{2}$", ErrorMessage = "2 Decimal Places Required")]
        public decimal Volume { get; set; }
    }
}