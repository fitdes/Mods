using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.FormsTablesLib;
using MODS.Tools;
using MODS.Utils.FuelDataUtils;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Pages.Services.FuelData
{

    public class FuelData_ViewMenuModel : PageModel
    {
        [BindProperty] //makes accessible on page and model
        public FuelPdfData Pdf_Data { get; set; }

        public string UploadPdf()
        //public string UploadPdf(string Supplier)
        {
            string html = string.Empty;

            //instantiate class to build html queries
            //HtmlBuilder htmlBuilder = new HtmlBuilder();

            //if (Supplier == "Concawe")
            //{
            PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
            for (int i = 1; i < fuel_certificate.TableRow.Count; i++)
            {
                int j = i - 1;
                //add input element to 2nd column (value column) of table --> allows user to edit values before submitting form
                //set name attribute as name (as string) of object to bind to
                fuel_certificate.TableRow[i].Columns[1].Input = new TableColumn_Input { Type = "text", Name = "fuelTableData[" + j + "].Value" };
            }
            //html = HtmlBuilder.BuildTable(fuel_certificate.TableRow, 7); //final arg = width of text box
                                                                         //}
            return html;
        }

        public string GetPdf()
        {
            return string.Empty;
        }
        //add form data classes/lists to parameters of function called on submission to access form data
        public void OnPostSubmit(List<FuelTableData> fuelTableData)
        {
            if (ModelState.IsValid)
            {
                //save data to sql db
                //SubmitSqlData.SaveFuelData();
                //now call sql function etc here
                for (int i = 0; i < fuelTableData.Count; i++)
                {
                    System.Diagnostics.Debug.Write(fuelTableData[i].Value);
                }
            }
        }



        //public ActionResult Download()
        //{
        //    PdfDataTags.DataAndSourceDoc document = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(GlobalNames.httpSessObj_FuelCert);

        //    //var cd = new System.Net.Mime.ContentDisposition
        //    //{
        //    //    // for example foo.bak
        //    //    FileName = document.MetaData.FileName,

        //    //    // always prompt the user for downloading, set to true if you want 
        //    //    // the browser to try to show the file inline
        //    //    Inline = true,
        //    //};
        //    ////Response.AppendTrailer("Content-Disposition", cd.ToString());

        //    //Response.Headers["Content-Disposition"] = cd.ToString();

        //    //https://github.com/aspnet/Announcements/issues/60
        //    //HttpContext.Request.Headers["Content-Disposition"] = $"inline; filename={document.MetaData.FileName}";

        //    //return File(document.SourceFileBytes, "application/pdf");
        //    return File(document.SourceFileBytes, "application/pdf", new ContentDisposition
        //    {
        //        Inline = true,
        //        FileName = document.MetaData.FileName
        //    });
        //}
        //protected virtual FileContentResult File(byte[] fileContents, string contentType, ContentDisposition contentDisposition)
        //{
        //    var result = new FileContentResultWithContentDisposition(fileContents, contentType, contentDisposition);
        //    return result;
        //}

        //public class FileContentResultWithContentDisposition : FileContentResult
        //{
        //    private const string ContentDispositionHeaderName = "Content-Disposition";

        //    public FileContentResultWithContentDisposition(byte[] fileContents, string contentType, ContentDisposition contentDisposition)
        //        : base(fileContents, contentType)
        //    {
        //        // check for null or invalid ctor arguments
        //        ContentDisposition = contentDisposition;
        //    }

        //    public ContentDisposition ContentDisposition { get; private set; }

        //}

        public IActionResult OnPostBack()
        {
            //redirect back to menu
            return new RedirectToPageResult("/Services/FuelData/FuelData_MainMenu");
        }

        public string PdfFromBytes()
        {
            //https://viethoblog.wordpress.com/2016/08/30/loaddisplay-pdf-from-base64-string-bonus-ie-workaround/

            //get byte array out of session storage here
            PdfDataTags.DataAndSourceDoc dataandSourceDoc = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
            byte[] pdfBytes = dataandSourceDoc.SourceFileBytes;

            string s = System.Convert.ToBase64String(pdfBytes, 0, pdfBytes.Length);
            return s;
        }

    }
    public class FuelTableData
    {
        [Required]
        public string Value { get; set; }
    }
    public class FuelPdfData
    {
        [Required(ErrorMessage = "Please select supplier")]
        public string Supplier { get; set; }
        [Required(ErrorMessage = "Please select fuel type")]
        public string FuelType { get; set; }
        [Required(ErrorMessage = "Please select RON")]
        public int RON { get; set; }
        public string FileName { get; set; }
    }

}