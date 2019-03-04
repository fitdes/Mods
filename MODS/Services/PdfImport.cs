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
        //public static List<PdfDataTags.FuelData> ImportPdf(string fileName)
        public static PdfDataTags.FuelandSource ImportPdf(string fileName)
        {
            //example filename - should be driven by form
            fileName = "\\\\ukmptnhc0101\\Non Project Data\\Fuel Sample Data\\Barrelled fuel CofA's\\Concawe\\CAF-W18-814 Certificate of Analysis Concawe Case 2 R102-10-3.4.pdf";
            //structure to hold fuel data
            List<PdfDataTags.FuelData> fuelData = new List<PdfDataTags.FuelData>();
            //find document
            PdfDocument inputDocument = PdfReader.Open(fileName,PdfDocumentOpenMode.ReadOnly);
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
                List<PdfDataTags.FuelData> newFuelData = DecipherPdf(String.Join("", text));
                fuelData.AddRange(newFuelData);
                //Imported = new List<FuelData>();

            }

            //NEW structure to hold fuel and source file
            
            byte[] pdfBytes = System.IO.File.ReadAllBytes(fileName); //System.IO.File.WriteAllBytes("myfile.pdf", bytes);
            PdfDataTags.FuelandSource fuelandSource = new PdfDataTags.FuelandSource(fuelData, pdfBytes);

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

        private static List<PdfDataTags.FuelData> DecipherPdf(string fullText)
        {

            //breaks down long string into ordered List of Fuel Data
            return PdfDataTags.ExtractPdfData(fullText);

            /*
                calculate hc and oc ratios, AFR unox and AFR ox.
                sanity check on H+C+O.
            */
        }

        //public static PdfDataTags.FuelData ExtractString(string s, PdfDataTags.BookEnd bookEnd)
        //{
        //    //consant for N/A limit
        //    double nullDub = -999.999;
        //    string comment = string.Empty;
        //    string line = string.Empty;
        //    //find and extract line
        //    int startIndex = s.IndexOf(bookEnd.StrStart);
        //    int endIndex = s.IndexOf(bookEnd.StrEnd);
        //    if (startIndex > 0 && endIndex > 0)
        //    {
        //        line = s.Substring(startIndex, endIndex - startIndex);
        //        //check existence of method, min and max
        //        if (line.Contains(bookEnd.StrMiddle))
        //        {

        //        }
        //        else
        //        {
        //            comment += "-Analysis method mismatch between fuel data and record";
        //        }
        //        if (bookEnd.LimMin > nullDub && line.Contains(Convert.ToString(bookEnd.LimMin)))
        //        {

        //        }
        //        else
        //        {
        //            comment += "-Lower limit mismatch between fuel data and record";
        //        }
        //        if (bookEnd.LimMax > nullDub && line.Contains(Convert.ToString(bookEnd.LimMax)))
        //        {
        //            //no comment
        //        }
        //        else
        //        {
        //            comment += "-Upper limit mismatch between fuel data and record";
        //        }

        //        line = dataCharacters(line, bookEnd);
        //    }

        //    PdfDataTags.FuelData fuelData = new PdfDataTags.FuelData(bookEnd.Field, line, comment);

        //    return fuelData;
        //}

        public static string dataCharacters(string s, PdfDataTags.BookEnd bookEnd)
        {
            return s.Substring(s.Length - (bookEnd.Chars + 1));
        }
    }
}
