using System.Collections.Generic;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;
using System.IO;
using System;

namespace MODS.Utils.FuelDataUtils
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
                fullText += string.Join("", text);
            }

            //determine pdf type using data
            string fuel = PdfFuelType.Fuel(fullText);

            if (fuel != "")
            {
                List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>();
                bookEnds = PdfBookends.GenerateBookends(fuel);

                //break down text using definitions
                //PdfDataTags.TableData newFuelData = PdfDataTags.ExtractPdfData(fullText, bookEnds);

                // tableData.Add(newFuelData);            
                tableData.Add(ExtractPdfData(fullText, bookEnds));

                //structure to hold metadata
                PdfDataTags.MetaData metaData = new PdfDataTags.MetaData(FileName, fuel, FuelCertStringToList.ExtractFuelBlend(fullText), FuelCertStringToList.ExtractDate(fullText));

                double? hydrogen = null;
                double? carbon = null;
                double? oxygen = null;
                double? hcRatio = null;
                double? ocRatio = null;
                double? afrStoic = null;
                double? afrStoicOx = null;
                double? hcoSanity = null;

                //pulls paginated rows into single structure
                List<List<string>> tableRow = new List<List<string>>();
                for (int i = 0; i < tableData.Count; i++)
                {
                    for (int j = 0; j < tableData[i].TableRows.Count; j++)
                    {
                        tableRow.Add(tableData[i].TableRows[j]);
                        if (tableData[i].TableRows[j][0] == "Hydrogen" && tableData[i].TableRows[j][2] == "Pass")
                        {
                            hydrogen = Convert.ToDouble(tableData[i].TableRows[j][1]);
                        }
                        if (tableData[i].TableRows[j][0] == "Carbon" && tableData[i].TableRows[j][2] == "Pass")
                        {
                            carbon = Convert.ToDouble(tableData[i].TableRows[j][1]);
                        }
                        if (tableData[i].TableRows[j][0] == "Oxygen" && tableData[i].TableRows[j][2] == "Pass")
                        {
                            oxygen = Convert.ToDouble(tableData[i].TableRows[j][1]);
                        }
                    }
                }
                /*
        calculate hc and oc ratios, AFR unox and AFR ox.
        sanity check on H+C+O.
    */
                if (fuel != "Diesel")
                {
                    if (carbon != null)
                    {
                        if (hydrogen != null)
                        {
                            hcRatio = Convert.ToDouble(hydrogen) / Convert.ToDouble(carbon) * (12.01 / 1.008);
                            tableRow.Add(new List<string>
                    {
                        "HCRatio",Math.Round((Double)hcRatio,3).ToString(),"Pass"
                    });
                            afrStoic = (34.562 * (4 + Convert.ToDouble(hcRatio)) / (12.011 + (1.008 * Convert.ToDouble(hcRatio))));
                        }
                        else
                        {
                            tableRow.Add(new List<string>
                    {
                        "HCRatio","NaN","Fail"
                    });
                        }
                        if (oxygen != null)
                        {
                            ocRatio = Convert.ToDouble(oxygen) / Convert.ToDouble(carbon) * (12.01 / 16);
                            tableRow.Add(new List<string>
                    {
                        "OCRatio",Math.Round((Double)ocRatio,5).ToString(),"Pass"
                    });
                            afrStoicOx = (4 + hcRatio - 2 * ocRatio) * (32 + 3.773 * 28.16) / (4 * (12.011 + 1.008 * hcRatio + 16 * ocRatio));

                        }
                        else
                        {
                            tableRow.Add(new List<string>
                    {
                        "OCRatio","NaN","Fail"
                    });
                        }
                    }
                    if (afrStoic != null)
                    {
                        tableRow.Add(new List<string>
                    {
                        "AFRSt",Math.Round((Double)afrStoic,2).ToString(),"Pass"
                    });
                    }
                    else
                    {
                        tableRow.Add(new List<string>
                    {
                        "AFRSt","NaN","Fail"
                    });
                    }
                    if (afrStoicOx != null)
                    {
                        tableRow.Add(new List<string>
                    {
                        "AFRStOx",Math.Round((Double)afrStoicOx,2).ToString(),"Pass"
                    });
                    }
                    else
                    {
                        tableRow.Add(new List<string>
                    {
                            "AFRStOx","NaN","Fail"
                        });
                    }

                    if (carbon != null && hydrogen != null && oxygen != null)
                    {
                        hcoSanity = carbon + hydrogen + oxygen;
                        if ((Math.Abs(hcoSanity.Value - 100.0)) < 1)
                        {
                            tableRow.Add(new List<string>
                            {
                                "H+C+O",Math.Round((Double)hcoSanity,2).ToString(),"Pass"
                            });
                        }
                        else
                        {
                            tableRow.Add(new List<string>
                            {
                                "H+C+O",Math.Round((Double)hcoSanity,2).ToString(),"Fail"
                            });
                        }
                    }
                    else
                    {
                        tableRow.Add(new List<string>
                {
                    "H+C+O","NaN","Fail"
                });
                    }
                }

                //find date and blend to show on screen

                PdfDataTags.DataAndSourceDoc fuelandSource = new PdfDataTags.DataAndSourceDoc(tableRow, pdfBytes, metaData); //, Pdf_Data.Supplier);

                //return fuelData;
                return fuelandSource;
            }
            else
            {
                return null;
            }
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
                TableRows = new List<List<string>>()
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

            foreach (PdfDataTags.BookEnd bookEnd in bookEnds)
            {
                List<string> row = FuelCertStringToList.ExtractString(fullText, bookEnd);

                if (row[1] != string.Empty)
                {
                    tableData.TableRows.Add(row);
                }
            }
            return tableData;
        }
    }
}
