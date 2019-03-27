using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Http;
using MODS.Pages.Services.FuelData;

namespace MODS.Tools
{
    //Class of fuel data categories
    public class FuelData
    {
        public string Test { get; set; }
        public string Method { get; set; }
        public string Unit { get; set; }
        public string LimMax { get; set; }
        public string LimMin { get; set; }
        public string Result { get; set; }
    }
    public class SupplierData
    {
        public string FuelBlendNo { get; set; }
        public string FuelType { get; set; }
        public string Customer { get; set; }
        public string Contact { get; set; }
        public string OrderNo { get; set; }
        public DateTime Date { get; set; }
        public string SampleRecCondition { get; set; }
        public DateTime DateRec { get; set; }
        public string Notes { get; set; }
        public string WhoAuth { get; set; }
        public DateTime DateAuth { get; set; }
    }

    public static class FuelCertificateImport
    {
        //public static PdfDataTags.DataAndSourceDoc ImportPdf(IFormFile document)
        public static PdfDataTags.DataAndSourceDoc ImportPdf(string FileName)
        {
            //structure to hold fuel data
            List<PdfDataTags.TableData> tableData = new List<PdfDataTags.TableData>();
            //string to hold pdf
            string fullText = string.Empty;
            //example filename - should be driven by form
           // fileName = "\\\\ukmptnhc0101\\Non Project Data\\Fuel Sample Data\\Barrelled fuel CofA's\\Concawe\\CAF-W18-814 Certificate of Analysis Concawe Case 2 R102-10-3.4.pdf";
            //find document
            PdfDocument inputDocument = PdfReader.Open(FileName, PdfDocumentOpenMode.ReadOnly);
            //count pages for loop
            //int count = inputDocument.PageCount;
            //import pages
            for (int thisPage = 0; thisPage < inputDocument.PageCount; thisPage++)
            {
                //extract page
                PdfPage page = inputDocument.Pages[thisPage];
                //extract content
                var content = ContentReader.ReadContent(page);
                //convert to text
                var text = content.ExtractAllText();
                //concantenate pages
                fullText += String.Join("", text);
            }

            //determine pdf type using data
            //int fuel = PdfFuelType.Fuel(fullText);

            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>();
            bookEnds = PdfBookends.GenerateBookends(PdfFuelType.Fuel(fullText));

            //break down text using definitions
            //PdfDataTags.TableData newFuelData = PdfDataTags.ExtractPdfData(fullText, bookEnds);
            /*
                calculate hc and oc ratios, AFR unox and AFR ox.
                sanity check on H+C+O.
            */

           // tableData.Add(newFuelData);            
            tableData.Add(PdfDataTags.ExtractPdfData(fullText, bookEnds));            

            //NEW structure to hold fuel and source file
            byte[] pdfBytes = System.IO.File.ReadAllBytes(FileName); //System.IO.File.WriteAllBytes("myfile.pdf", bytes);

            //pulls paginated rows into single structure
            List<TableRow> tableRow = new List<TableRow>();
            for (int i = 0; i < tableData.Count; i++)
            {
                for (int j = 0; j < tableData[i].TableRows.Count; j++)
                {
                    tableRow.Add(tableData[i].TableRows[j]);
                }
            }

            PdfDataTags.DataAndSourceDoc fuelandSource = new PdfDataTags.DataAndSourceDoc(tableRow, pdfBytes, FileName); //, Pdf_Data.Supplier);

            //return fuelData;
            return fuelandSource;
        }

        public static IEnumerable<string> ExtractAllText(this CObject cObject)
        {
            if (cObject is COperator)
            {
                var cOperator = cObject as COperator;
                if (cOperator.OpCode.Name == OpCodeName.Tj.ToString() ||
                    cOperator.OpCode.Name == OpCodeName.TJ.ToString())
                {
                    foreach (var cOperand in cOperator.Operands)
                        foreach (var txt in ExtractAllText(cOperand))
                            yield return txt;
                }
            }
            else if (cObject is CSequence)
            {
                var cSequence = cObject as CSequence;
                foreach (var element in cSequence)
                    foreach (var txt in ExtractAllText(element))
                        yield return txt;
            }
            else if (cObject is CString)
            {
                var cString = cObject as CString;
                yield return cString.Value;
            }
        }


        public static string DataCharacters(string s, PdfDataTags.BookEnd bookEnd)
        {
            return s.Substring(s.Length - (bookEnd.Chars + 1));
        }
    }
}
