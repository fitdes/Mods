using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using Microsoft.AspNetCore.Http;
using MODS.Services;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Text;
using System.IO;

namespace MODS.Pages.Services.FuelData
{
    public class FuelData_ViewMenuModel : PageModel
    {
        HttpSessionObjects httpObjects = new HttpSessionObjects();

        private static readonly string _pdfKey = "sourceFile";

        private readonly IMemoryCache _cache;  //https://stackoverflow.com/questions/34857145/cache-asp-net-doesnt-exist-asp-net-5
        public FuelData_ViewMenuModel (IMemoryCache cache)
        {
            _cache = cache ?? throw new ArgumentNullException("cache");
        }
        //[TempData]
        //public byte[] SourcePdf { get; set; }


        public string ScanPdf(string Supplier)
        {
            string html = string.Empty;

            //instantiate class to build html queries
            HtmlBuilder htmlBuilder = new HtmlBuilder();

            if (Supplier == "Concawe")
            {
                PdfDataTags.FuelandSource fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.FuelandSource>(httpObjects.fuelCert);

                this._cache.Set(_pdfKey, fuel_certificate.SourceFile, new MemoryCacheEntryOptions());

                List<string> columns = new List<string> { "Field", "Value", "Comments" }; //, "Source file" };

                //using (ICacheEntry cacheEntry = _cache.CreateEntry(_pdfKey))
                //{
                //    cacheEntry.Value = fuel_certificate.SourceFile;
                //    //fuel_certificate.SourceFile
                //}

                //SourcePdf = fuel_certificate.SourceFile;

                html = htmlBuilder.Table(columns, fuel_certificate);
            }
            return html;
        }

        //public FileStreamResult GetPdf()
        public byte[] GetPdf()
        {
            //var thisPdf = this._cache.Get(_pdfKey);

            //MemoryStream workStream = new MemoryStream();

            byte[] thisPdf = _cache.Get(_pdfKey) as byte[];

            return thisPdf;

            //workStream.Write(thisPdf, 0, thisPdf.Length);
            //workStream.Position = 0;

            //return new FileStreamResult(workStream, "application/pdf");

            //return File(workStream, "application/pdf", "newPdf.pdf");
        }
    }
}