using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.TestEngDbModels;
using MODS.Tools;
using MODS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Rewrite.Internal.UrlMatches;

namespace MODS.Pages.Services.Graphing
{
    public class DashModel : PageModel
    {
        #region Private Properties

        private readonly TestEngContext databaseManager;

        #endregion

        #region Default Constructor method

        public DashModel(TestEngContext databaseManagerContext)
        {
            try
            {
                this.databaseManager = databaseManagerContext;
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
        }

        #endregion

        #region Public Properties

        [BindProperty]
        public DashDataViewModel DashDataVM { get; set; }
        [BindProperty]
        public ChartData Chart_Data { get; set; }
        [BindProperty]
        public LiveData Live_Data { get; set; }

        #endregion

        #region On Get method

        public async Task OnGet(string column = "EngTorqueObs")
        {
            BindSalesChart(column);
            //    // Initialisation
            //    this.DashDataVM = new DashDataViewModel();
            //    this.DashDataVM.Channel = channel;
            //    this.DashDataVM.GetLiveDataChannels = new List<SpGetLiveDataChannel>();

            //    try
            //    {
            //        // Verification
            //        if (this.DashDataVM.Channel != "")
            //        {
            //            // Settings
            //            var details = await this.databaseManager.GetLiveDatabyChannelAsync(this.DashDataVM.Channel);
            //            this.DashDataVM.GetLiveDataChannels = details.ToList();
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.Write(ex);
            //    }
        }

        #endregion

        #region On Post Detail method

        //public IActionResult OnPostDetail()
        //{
        //    try
        //    {
        //        // Verification.
        //        if (ModelState.IsValid)
        //        {
        //            // Settings.
        //            string path = "/Dash";

        //            // Info.
        //            return this.RedirectToPage(path, new { channel = this.DashDataVM.Channel });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Write(ex);
        //    }

        //    // Info
        //    return this.Page();
        //}

        #endregion

        //public void LoadData()
        //{
        //    //clear session variables first to avoid previous values being loaded into form
        //    ClearSession.Form("graphDemo");

        //    //get names from class into list to use as a drop-down
        //    //https://stackoverflow.com/questions/737151/how-to-get-the-list-of-properties-of-a-class
        //    List<string> channels = ListClassProperties.PropertiesFromType(Chart_Data);

        //    using (var context = new TestEngContext())
        //    {

        //    }
        //}

        #region to plot

        protected void ChannelSelection(object sender, EventArgs e)
        {

        }

        public void BindSalesChart(string column = "EngCltFlow", int locID = 2)
        {
            //using (TestEngContext _context = new TestEngContext())
            //{
            //    //var data = context.LiveData.Select(d => new { d.channell }).ToList();
            //    var data = _context.LiveData.Where(e => e.GetType().GetProperty(column).GetValue(_context, null)).ToList();
            //}

            using (var context = new TestEngContext())
            {
                //https://stackoverflow.com/questions/21084916/dynamically-select-columns-in-runtime-using-entity-framework

                // var res = context.GetType().GetProperty(column).GetValue(context, null);

                List<object> _context = context.LiveData.Where(x => x.LocationTypeId == locID).Select(e => e.GetType().GetProperty(column).GetValue(e, null)).ToList();
                //if (_context == null) return 0;

                var _value = _context.GetType().GetProperties().Where(a => a.Name == column).Select(p => p.GetValue(_context, null)).FirstOrDefault();

                //return _value != null ? Convert.ToInt32(_value.ToString()) : 0;

                //https://stackoverflow.com/questions/24732724/dynamic-column-name-in-linq
                //var items = new List<ChartData>(); //fill it up

                //var result = context.LiveData
                //    .Select(x)
                //int debug = 1;
            }
        }
        //protected override IQueryable<T> Execute<T>(IQueryable<T> original, string propertyName)
        //{
        //    var parameter = Expression.Parameter(typeof(T));
        //    var property = Expression.PropertyOrField(parameter, propertyName);
        //    var constant = Expression.Constant(Name);

        //    Expression predicate;
        //    //if (RequestExactMatch())
        //    //{
        //        predicate = Expression.Equal(property, constant);
        //    //}
        //    //else
        //    //{
        //    //    predicate = Expression.Call(property, "Contains", null, constant);
        //    //}

        //    var lambda = Expression.Lambda<Func<T, bool>>(predicate, parameter);

        //    return original.Where(lambda);
        //}

        #endregion

        public string DropDownHTML()
        {
            //pulls list of channels from NormNames table
            TestEngContext testEngContext = new TestEngContext();

            //https://stackoverflow.com/questions/37205657/how-to-select-then-orderby-using-linq/37205907
            //List<string> channels = testEngContext.NormNames
            //    .OrderBy(x => x)
            //    .Select(x => x.NormName)
            //    .ToList();
            // ==
            //https://docs.microsoft.com/en-us/aspnet/core/data/ef-rp/update-related-data?view=aspnetcore-2.2
            var chanTemp = from d in testEngContext.NormNames
                           orderby d.NormName
                           select d.NormName;
            List<string> channels = chanTemp.ToList();

            string dropdown = HtmlBuilder.BuildDropdown(channels);
            return dropdown;
        }

        public List<ChartData> ItemSelected(string channel)
        {
            LiveData liveData = new LiveData();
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