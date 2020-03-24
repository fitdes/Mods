using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_FuelSelectorModel : PageModel
    {
        private readonly TestEngContext _context;

        public FuelData_FuelSelectorModel(TestEngContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["TankTypeId"] = new SelectList(_context.TankType, "TankTypeId", "TankType1");
            return Page();
        }

        [BindProperty]
        public FuelType FuelType { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.FuelType.Add(FuelType);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                return new RedirectResult("/Services/FuelData/FuelData_SubmitForm");
            }
            else
            {
                return Page();
            }
        }
        //public JsonResult OnPostBuildTable(string sortFilter, string column, string[] values, string tableType, string tableName = "Fuel")
        //{
        //    var (html, display) = TableBuild.Build(tableName, tableType, sortFilter, ConvertColumnNames.Convert(TableColumnLists.fuelTableColumns, column), values);
        //    return new JsonResult(JsonConvert.SerializeObject(new List<string> { html, display }));
        //}

        public JsonResult OnPostGetTable(string tableName)
        {
            TableParams tableParams = new TableParams
            {
                TableName = tableName.ToLower()
            };
            List<dynamic> tableData = TableBuildSimple.StandardTable(tableParams);

            return new JsonResult(tableData);
        }

    }
}