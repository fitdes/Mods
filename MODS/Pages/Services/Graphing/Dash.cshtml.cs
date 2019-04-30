using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using System.Collections.Generic;
using System.Linq;


namespace MODS.Pages.Services.Graphing
{
    public class DashModel : PageModel
    {
        [BindProperty]
        public ChartData Chart_Data { get; set; }

        public void OnGet()
        {

        }

        public void LoadData()
        {
            //clear session variables first to avoid previous values being loaded into form
            ClearSession cs = new ClearSession();
            cs.Form("graphDemo");

            //get names from class into list to use as a drop-down
            //https://stackoverflow.com/questions/737151/how-to-get-the-list-of-properties-of-a-class
            List<string> channels = ListClassProperties.PropertiesFromType(Chart_Data);



            using (var context = new TestEngContext())
            {

            }
        }
        public string DropDownHTML()
        {
            LiveData _liveData = new LiveData();
            List<string> channels = ListClassProperties.PropertiesFromType(_liveData).ToList();
            HtmlBuilder htmlBuilder = new HtmlBuilder();
            string dropdown = htmlBuilder.BuildDropdown(channels);
            return dropdown;
        }

        public class ChartData
        {
            public string Channel { get; set; }
            public decimal? Value { get; set; }
        }
    }
}