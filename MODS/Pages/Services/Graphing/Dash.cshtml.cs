using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using System;
using System.Collections.Generic;
using System.Linq;


namespace MODS.Pages.Services.Graphing
{
    public class DashModel : PageModel
    {
        [BindProperty]
        public ChartData Chart_Data { get; set; }
        [BindProperty]
        public LiveData Live_Data { get; }


        public void OnGet()
        {

        }

        public void LoadData()
        {
            //clear session variables first to avoid previous values being loaded into form
            ClearSession.Form("graphDemo");

            //get names from class into list to use as a drop-down
            //https://stackoverflow.com/questions/737151/how-to-get-the-list-of-properties-of-a-class
            List<string> channels = ListClassProperties.PropertiesFromType(Chart_Data);

            using (var context = new TestEngContext())
            {

            }
        }
        public string DropDownHTML()
        {
            //pulls list of channels from LiveData table
            //LiveData liveData = new LiveData();
            //NormNames normNames = new NormNames();
            TestEngContext testEngContext = new TestEngContext();

            //https://stackoverflow.com/questions/37205657/how-to-select-then-orderby-using-linq/37205907
            List<string> channels = testEngContext.NormNames
                .OrderBy(x => x)
                .Select(x => x.NormName)
                .ToList();

            string dropdown = HtmlBuilder.BuildDropdown(channels);
            return dropdown;
        }

        public List<ChartData> ItemSelected(string channel)
        {
            List<ChartData> chartDatas = new List<ChartData>();



            return chartDatas;
        }

        public class ChartData
        {
            public string Point { get; set; }
            public decimal? Value { get; set; }
        }

    }
}