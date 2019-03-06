using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;

namespace MODS.Services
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
        public static PdfDataTags.DataandSourceDoc ImportPdf(string fileName)
        //public static PdfDataTags.FuelandSource ImportPdf(string fileName)
        {
            //example filename - should be driven by form
            fileName = "\\\\ukmptnhc0101\\Non Project Data\\Fuel Sample Data\\Barrelled fuel CofA's\\Concawe\\CAF-W18-814 Certificate of Analysis Concawe Case 2 R102-10-3.4.pdf";
            //structure to hold fuel data
            List<PdfDataTags.TableData> tableData = new List<PdfDataTags.TableData>();
            //List<TableRow> fuelData = new List<TableRow>();
            //find document
            PdfDocument inputDocument = PdfReader.Open(fileName, PdfDocumentOpenMode.ReadOnly);
            //count pages for loop
            int count = inputDocument.PageCount;
            //import pages
            for (int iPages = 0; iPages < count; iPages++)
            {
                //extract page
                PdfPage page = inputDocument.Pages[iPages];
                //extract content
                var content = ContentReader.ReadContent(page);
                //convert to text
                var text = content.ExtractAllText();
                //break down text using definitions
                PdfDataTags.TableData newFuelData = DecipherPdf(String.Join("", text));

                tableData.Add(newFuelData);

                //    fuelData.Add(new PdfDataTags.TableData()
                //    {
                //        TableRows = new List<TableRow>()
                //        {
                //            newFuelData
                //        };
                //    });



                //fuelData.AddRange(newFuelData);
                //Imported = new List<FuelData>();

            }

            //NEW structure to hold fuel and source file
            byte[] pdfBytes = System.IO.File.ReadAllBytes(fileName); //System.IO.File.WriteAllBytes("myfile.pdf", bytes);
            //pulls paginated rows into single structure
            List<TableRow> tableRow = new List<TableRow>();
            for (int i = 0; i < tableData.Count; i++)
            {
                for (int j = 0; j < tableData[i].TableRows.Count; j++)
                {
                    tableRow.Add(tableData[i].TableRows[j]);
                }
            }

            //List<PdfDataTags.TableData> tableData = new List<PdfDataTags.TableData>();
            //tableData.Add(new List<PdfDataTags.TableData>
            //        {
            //            new List<PdfDataTags.TableData>{tableRow}
            //        });


            PdfDataTags.DataandSourceDoc fuelandSource = new PdfDataTags.DataandSourceDoc(tableRow, pdfBytes);

            int isfdf = 314;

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

        private static PdfDataTags.TableData DecipherPdf(string fullText)
        {

            //breaks down long string into ordered List of Fuel Data
            return PdfDataTags.ExtractPdfData(fullText);

            /*
                calculate hc and oc ratios, AFR unox and AFR ox.
                sanity check on H+C+O.
            */
        }

        public static string DataCharacters(string s, PdfDataTags.BookEnd bookEnd)
        {
            return s.Substring(s.Length - (bookEnd.Chars + 1));
        }
    }
}
