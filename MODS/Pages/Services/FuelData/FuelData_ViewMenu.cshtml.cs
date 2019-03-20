using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Tools;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace MODS.Pages.Services.FuelData
{

	public class FuelData_ViewMenuModel : PageModel
	{
		HttpSessionObjects httpObjects = new HttpSessionObjects();

		public string ScanPdf(string Supplier)
		{
			string html = string.Empty;

			//instantiate class to build html queries
			HtmlBuilder htmlBuilder = new HtmlBuilder();

			if (Supplier == "Concawe")
			{
				PdfDataTags.DataandSourceDoc fuel_certificate = HttpContext.Session.GetObject<PdfDataTags.DataandSourceDoc> (HttpSessionObjects.fuelCert);
				for (int i = 1; i < fuel_certificate.TableRow.Count; i++)
				{
					int j = i - 1;
					//add input element to 2nd column (value column) of table --> allows user to edit values before submitting form
					//set name attribute as name (as string) of object to bind to
					fuel_certificate.TableRow[i].Columns[1].Input = new TableColumn_Input { Type = "text", Name = "fuelTableData[" + j + "].Value" };
				}
				html = htmlBuilder.BuildTable(fuel_certificate.TableRow, 7); //final arg = width of text box
			}
			return html;
		}

		public string GetPdf()
		{
			return string.Empty;
		}
		public void OnPostSubmit(List<FuelTableData> fuelTableData)	//add form data classes/lists to parameters of function called on submission to access form data
		{
			if (ModelState.IsValid)
			{
				//now call sql function etc here
				for (int i = 0; i < fuelTableData.Count; i++)
				{
					System.Diagnostics.Debug.Write(fuelTableData[i].Value);
				}
			}
		}

		public string PdfFromBytes()
		{
			//https://viethoblog.wordpress.com/2016/08/30/loaddisplay-pdf-from-base64-string-bonus-ie-workaround/

			//get byte array out of session storage here
			PdfDataTags.DataandSourceDoc dataandSourceDoc = HttpContext.Session.GetObject<PdfDataTags.DataandSourceDoc>(HttpSessionObjects.fuelCert);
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
}