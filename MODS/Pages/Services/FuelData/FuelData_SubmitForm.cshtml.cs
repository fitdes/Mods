using System.Collections.Generic;
using FormsTablesLib;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.FormsTablesLib;
using MODS.Utils.FuelDataUtils;
using MODS.Utils.PDFUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Extensions;
using System.Linq;
using MODS.Utils.FormUtils;
using System.ComponentModel.DataAnnotations;
using System;
using Newtonsoft.Json;

namespace MODS.Pages.Services.FuelData
{

    public class FuelData_SubmitFormModel : PageModel
    {
        [BindProperty]
        public List<decimal> pdfData { get; set; } = new List<decimal>();
        [BindProperty]
        [Required(ErrorMessage = "Fuel Tank Required!")]
        public string fuelTankLocation { get; set; }

        [Required(ErrorMessage = "Fuel Type Required!")]
        public string fuelpdftype { get; set; }
        [Required(ErrorMessage = "Date Required!")]
        public string date { get; set; }
        [Required(ErrorMessage = "Fuel Blend Required!")]
        public string fuelblend { get; set; }

        //hosting environment for pdfs
        private IHostingEnvironment env;
        public FuelData_SubmitFormModel(IHostingEnvironment _env)
        {
            env = _env;
        }

        //function to build table containing pdf data
        public string BuildHtmlTable()
        {
            //init html string
            string html = string.Empty;

            //get pdf data from session
            PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);

            //build list of table rows
            fuel_certificate.TableRows = BuildHTMLTableElements.Build(fuel_certificate.TableRows, fuelDataTableInputColumnNo, fuelDataTableInputHtml);

            //remove last column for each row --> don't want it to be displayed but instead use info to highlight cell if an error is present
            foreach (List<string> row in fuel_certificate.TableRows)
            {
                row.RemoveAt(2);
            }

            //add header row
            fuel_certificate.TableRows.Insert(0, new List<string>
            {
               "Test", "Result"
            });

            //return
            return HtmlBuilder.BuildTable(fuel_certificate.TableRows);
        }
        public IActionResult OnPostBuildEmptyHtmlTable(string fuelType)
        {
            string tableHtml = BuildEmptyHtmlTable(fuelType);
            return Content(tableHtml);
        }

        public string BuildEmptyHtmlTable(string fuelType)
        {
            List<PdfDataTags.BookEnd> pdfBookends = PdfBookends.GenerateBookends(fuelType);
            List<List<string>> TableRows = new List<List<string>>();
            foreach (var row in pdfBookends)
            {
                TableRows.Add(new List<string> { row.Column, "", "Pass" });
            }

            TableRows = BuildHTMLTableElements.Build(TableRows, fuelDataTableInputColumnNo, fuelDataTableInputHtml);

            foreach (List<string> row in TableRows)
            {
                row.RemoveAt(2);
            }

            TableRows.Insert(0, new List<string>
            {
               "Test", "Result"
            });

            return HtmlBuilder.BuildTable(TableRows);
        }

        //save data to db on form submission
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //inititalise fuel data class
                FuelType fuel = new FuelType();

                //get values from session
                PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
                fuel.FuelType1 = fuel_certificate.MetaData.FuelType;
                fuel.FuelBlendNo = fuel_certificate.MetaData.FuelBlend;
                if (DateTime.TryParse(fuel_certificate.MetaData.Date, out DateTime dt))
                {
                    fuel.FuelTypeUpdated = dt;
                }
                else
                {
                    fuel.FuelTypeUpdated = DateTime.Now;
                }

                //pdf
                fuel.PdfBytes = fuel_certificate.SourceFileBytes;
                fuel.PdfName = fuel_certificate.MetaData.FileName;

                //user chosen tank #
                using (TestEngContext context = new TestEngContext())
                {

                    fuel.TankTypeId = context.TankType
                    .Where(x => x.TankType1 == fuelTankLocation)
                    .Single()
                    .TankTypeId;

                    //assign form values (from table) to database entity
                    fuel = FuelPDFToParameters.Assign(fuel, pdfData);

                    //save in db
                    context.FuelType.Add(fuel);

                    context.SaveChanges();
                }

                //delete pdf from storage as it is now stored in the db
                SavePDF.DeleteByName(fuel_certificate.MetaData.FileName, env);

                //clear all session variables for this form
                ClearSession.Form("fuelData");

                //add values to session storage for "FormSubmit" success message
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Fuel Data Entry Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Fuel Type:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Blend No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, fuel.FuelType1);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, fuel.FuelBlendNo);

                //redirect to form submission page
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }

        //constants for html table inputs
        private static int fuelDataTableInputColumnNo = 1;
        private static string fuelDataTableInputHtml = "<input type=\"text\" title=\"###REPLACETIT###\" value=\"###REPLACE###\" size=\"6\" name=\"pdfData[###INDEX###]\" />";
    }
}