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
using System.IO;
using System.Text;

namespace MODS.Tools
{
 
    public static class PdfImport
    {
        public static PdfDataTags.DataAndSourceDoc ImportPdf(MemoryStream ThisFile, string FileName, byte[] pdfBytes)
        {
            //structure to hold fuel data
            List<PdfDataTags.TableData> tableData = new List<PdfDataTags.TableData>();
            //string to hold pdf
            string fullText = string.Empty;

            //find document
            PdfDocument inputDocument = PdfReader.Open(ThisFile, PdfDocumentOpenMode.ReadOnly);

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
            string fuel = PdfFuelType.Fuel(fullText);

            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>();
            bookEnds = PdfBookends.GenerateBookends(fuel);

            //break down text using definitions
            //PdfDataTags.TableData newFuelData = PdfDataTags.ExtractPdfData(fullText, bookEnds);
            /*
                calculate hc and oc ratios, AFR unox and AFR ox.
                sanity check on H+C+O.
            */

            //find date and blend to show on screen

           // tableData.Add(newFuelData);            
            tableData.Add(ExtractPdfData(fullText, bookEnds));

            //structure to hold metadata
            PdfDataTags.MetaData metaData = new PdfDataTags.MetaData(FileName, fuel, FuelCertStringToList.ExtractFuelBlend(fullText), FuelCertStringToList.ExtractDate(fullText));

            //pulls paginated rows into single structure
            List<TableRow> tableRow = new List<TableRow>();
            for (int i = 0; i < tableData.Count; i++)
            {
                for (int j = 0; j < tableData[i].TableRows.Count; j++)
                {
                    tableRow.Add(tableData[i].TableRows[j]);
                }
            }
            
            PdfDataTags.DataAndSourceDoc fuelandSource = new PdfDataTags.DataAndSourceDoc(tableRow, pdfBytes, metaData); //, Pdf_Data.Supplier);

            //return fuelData;
            return fuelandSource;
        }

        //"black-box" code snippet from PdfSharp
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

        public static PdfDataTags.TableData ExtractPdfData(string fullText, List<PdfDataTags.BookEnd> bookEnds)
        {
            PdfDataTags.TableData tableData = new PdfDataTags.TableData
            {
                TableRows = new List<TableRow>()
            };

            //if (thisPage == 0)
            //{

            //}

            //fuel 1 = 95 RON
            //fuel 2 = 98 RON
            //fuel 3 = 100 RON
            //fuel 4 = 102 RON
            //fuel 5 = diesel

            //List<BookEnd> bookEnds = new List<BookEnd>();
            //bookEnds = PdfBookends.GenerateBookends(fuel);

            //find date in first page

            tableData.TableRows.Add(new TableRow
            {
                Columns = new List<TableColumn>
                    {
                        new TableColumn{Value = "Test"},
                        new TableColumn{Value = "Result"},
                        new TableColumn{Value = "Info"}
                    }
            });

            foreach (PdfDataTags.BookEnd bookEnd in bookEnds)
            {
                TableRow row = FuelCertStringToList.ExtractString(fullText, bookEnd);

                if (row.Columns[1].Value != string.Empty)
                {
                    tableData.TableRows.Add(row);
                }
            }
            return tableData;
        }
    }
}
