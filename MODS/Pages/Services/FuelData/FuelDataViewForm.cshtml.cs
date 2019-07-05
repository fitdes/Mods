using System.Collections.Generic;
using FormsTablesLib;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.FormsTablesLib;
using MODS.Utils.DataViewerUtils;
using MODS.Utils.FuelDataUtils;
using MODS.Utils.PDFUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using UtilitiesExtensionsLib.Extensions;
using MODS.Tools;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Rewrite.Internal.UrlMatches;
using Newtonsoft.Json;
using UtilitiesExtensionsLib.Utilities;
using System.Data;

using MODS.Utils.FormUtils;

namespace MODS.Pages.Services.FuelData
{

    public class FuelDataViewFormModel : PageModel
    {
        [BindProperty]
        public List<decimal> pdfData { get; set; } = new List<decimal>();
        [BindProperty]
        public TankType newFuelTankLocation { get; set; }

        //hosting environment for pdfs
        private IHostingEnvironment env;
        public FuelDataViewFormModel(IHostingEnvironment _env)
        {
            env = _env;
        }

        public string BuildHtmlTable()
        {
            string html = string.Empty;
            PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
            fuel_certificate.TableRows = BuildHTMLTableElements.Build(fuel_certificate.TableRows, TableLists.fuelDataHtmlElements);
            List<List<string>> condensedTableRows = new List<List<string>>();
            foreach (List<string> row in fuel_certificate.TableRows)
            {
                //List<string> _row = new List<string>
                //{
                //    row[0],row[1]
                //};
                condensedTableRows.Add(new List<string>
                {
                    row[0],row[1]
                }
                );
            }

            condensedTableRows.Insert(0, new List<string>	//add header row
			{
               "Test", "Result"
               // "Test", "Result", "Info"
            });
            return HtmlBuilder.BuildTable(condensedTableRows, true);
        }

        //add form data classes/lists to parameters of function called on submission to access form data
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //save data to sql db
                //inititalise class
                FuelType fuel = new FuelType();
                //get values from session
                PdfDataTags.DataAndSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataAndSourceDoc>(FuelGlobalNames.httpSessObj_FuelCert);
                fuel.FuelType1 = fuel_certificate.MetaData.FuelType;
                fuel.FuelBlendNo = fuel_certificate.MetaData.FuelBlend;
                //fuel.Date = fuel_certificate.MetaData.Date;
                //pdf
                fuel.PdfBytes = fuel_certificate.SourceFileBytes;
                fuel.PdfName = fuel_certificate.MetaData.FileName;
                //user chosen tank #
                using (TestEngContext context = new TestEngContext())
                {
                    fuel.TankTypeId = context.TankType.Where(x => x.TankType1 == newFuelTankLocation.TankType1).Single().TankTypeId;
                }

                //assign values from form to parameters
                fuel = FuelPDFToParameters.Assign(fuel, pdfData);
                //save in db
                using (TestEngContext context = new TestEngContext())
                {
                    context.FuelType.Add(fuel);
                    context.SaveChanges();
                }
                //delete pdf from storage as it is now stored in the db
                SavePDF.DeleteByName(fuel_certificate.MetaData.FileName, env);
                //clear all session variables for this form
                ClearSession.Form("fuelData");  //TO DO
                                                //add values to session storage for "FormSubmit" success message
                HttpContext.Session.SetString(FormSubmitSessionNames.formType, "Fuel Data Entry Form");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Fuel Type:");
                HttpContext.Session.SetString(FormSubmitSessionNames.heading2, "Blend No:");
                HttpContext.Session.SetString(FormSubmitSessionNames.value1, fuel.FuelType1);
                HttpContext.Session.SetString(FormSubmitSessionNames.value2, fuel.FuelBlendNo);
                //redirect
                return new RedirectResult("/Services/FormSubmit");
            }
            else
            {
                return Page();
            }
        }

        public string DropDownHTML(string target, int componentNo = 0)
        {
            return FormInputs.DropDowns(target, i: componentNo);
        }
    }
}