using MODS.FormsTablesLib;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MODS.Utils.FuelDataUtils
{
	public class FuelCertStringToList
    {
        #region warning messages
        private static readonly string analysisWarning = "-Method mismatch-";
        private static readonly string lowerWarning = "-Under-";
        private static readonly string upperWarning = "-Over-";
        private static readonly string NaN = "-NaN-";
        private static readonly string noWarning = "Pass";
        private static readonly string noData = "No match";

        #endregion

        public static TableRow ExtractString(string s, PdfDataTags.BookEnd bookEnd)
        {
            //consant for N/A limit
            double nullEntry = -999.999;
            string comment = string.Empty;
            string line = string.Empty;
            //find and extract line
            int startIndex = s.IndexOf(bookEnd.StrStart);
            int endIndex = s.IndexOf(bookEnd.StrEnd);
            if (startIndex > 0 && endIndex > 0)
            {
                line = s.Substring(startIndex, endIndex - startIndex);
                //check existence of method, min and max
                string tempMethod = bookEnd.StrMiddle;
                string lineTemp = string.Empty;

                if (IsContained(tempMethod," zxz "))
                {
                    int erCount = 0;
                    tempMethod = DataCharactersStart(bookEnd.StrMiddle, 0, bookEnd.StrMiddle.IndexOf(" zxz "));
                    if (IsContained(line, tempMethod))
                    {
                        bookEnd.StrMiddle = tempMethod;
                        lineTemp = DataCharactersStart(line, line.IndexOf(tempMethod)+tempMethod.Count()+4,6);
                    }
                    else
                    {
                        erCount++;
                        tempMethod = DataCharactersEnd(bookEnd.StrMiddle, bookEnd.StrMiddle.IndexOf(" zxz ")-2);
                        if (IsContained(line, tempMethod))
                        {
                            bookEnd.StrEnd = tempMethod;
                            lineTemp = DataCharactersStart(line, line.IndexOf(tempMethod) + tempMethod.Count() + 4, 6);
                            erCount--;
                        }
                    }
                    if (erCount > 0)
                    {
                        comment += analysisWarning;
                    }
                }
                else
                {
                    //if (!line.Contains(tempMethod))
                    if (!IsContained(line,tempMethod))
                    {
                        comment += analysisWarning;
                    }
                }

                //strip out data, reusing line
                if (lineTemp == string.Empty)
                {
                    lineTemp = DataCharactersEnd(line, bookEnd);
                }
                

                //EXCEPTION SECTION - pdf's are not fun to mine
                //fuel blend number exception
                if (bookEnd.Column == "Fuel Blend No")
                {
                    //reset errors for 
                    comment = string.Empty;
                    if (lineTemp.ToCharArray()[0] == ':')
                    {
                        line = DataCharactersEnd(lineTemp, bookEnd, 0);
                    }
                    else if (lineTemp.ToCharArray()[0] == 'A')
                    {
                        line = DataCharactersEnd(lineTemp, bookEnd, -1);
                    }
                    else
                    {
                        line = lineTemp;
                    }
                }
                //check RON hasn't overflowed
                else if (bookEnd.Column == "RON")
                {
                    if (lineTemp.ToCharArray()[0] == '5')
                    {
                        line = DataCharactersEnd(lineTemp, bookEnd, 0);
                    }
                    else
                    {
                        line = lineTemp;
                    }
                }
                //95 E10 ethanol exception
                else if (bookEnd.Column == "Ethanol")
                {
                    if (lineTemp.ToCharArray()[0] != '1' && lineTemp.ToCharArray()[1] == '9')
                    {
                        line = DataCharactersEnd(lineTemp, bookEnd, 0);
                    }
                    else
                    {
                        line = lineTemp;
                    }
                }
                //Net Cal. Val. exceptions
                else if (bookEnd.Column == "Net Cal. Val.")
                {
                    //98 E0 exception, Find "MJ/kg" and take 4 characters after


                    //if (bookEnd.StrEnd == "CONFIDENTIAL")
                    //{
                    startIndex = line.IndexOf("MJ/Kg");
                    if (startIndex == -1)
                    {
                        startIndex = line.IndexOf("MJ/kg");
                    }
                    if (startIndex > 0 && endIndex > 0)
                    {
                        line = DataCharactersStart(line, (startIndex + 5));
                    }
                    //}
                    //else if (lineTemp.ToCharArray()[0] != '1' && lineTemp.ToCharArray()[1] == '9')
                    //{
                    //    line = DataCharactersEnd(lineTemp, bookEnd, 0);
                    //}
                    //else
                    //{
                    //    line = lineTemp;
                    //}
                }
                //catch all
                else
                {
                    line = lineTemp;
                }

                //check value is a number
                if (bookEnd.Column != "Fuel Blend No")
                {
                    if (!IsNumeric(line))
                    {
                        comment = NaN;
                    }
                    else
                    {
                        //if line doesn't contain the correct limit and the limit is realistic
                        if (float.Parse(line, CultureInfo.InvariantCulture.NumberFormat) < bookEnd.LimMin)
                        {
                            comment += bookEnd.LimMin > nullEntry ? lowerWarning : string.Empty;
                        }
                        if (float.Parse(line, CultureInfo.InvariantCulture.NumberFormat) > bookEnd.LimMax)
                        {
                            comment += bookEnd.LimMax > nullEntry ? upperWarning : string.Empty;
                        }
                    }
                }
            }
            else
            {
                comment = noData;
            }

            //confirm good data
            if (comment == string.Empty)
            {
                comment += noWarning;
            }

            //TableRow row = new TableRow
            //{
            //    Columns = new List<TableColumn>
            //    {
            //        new TableColumn {Value = bookEnd.Column},
            //        new TableColumn {Value = line},
            //        new TableColumn {Value = comment}
            //    }
            //};

            return new TableRow
            {
                Columns = new List<TableColumn>
                {
                    new TableColumn{Value = bookEnd.Column},
                    new TableColumn{Value = line },
                    new TableColumn{Value = comment}
                }
            };
        }

        private static string DataCharactersEnd(string s, PdfDataTags.BookEnd bookEnd, int corrFact = 1)
        {
            //returns end characters of string plus corrFact. Send 0 to remove one from front
            return s.Substring(s.Length - (bookEnd.Chars + corrFact));
        }

        private static string DataCharactersEnd(string s, int charCount)
        {
            //returns end characters of string plus corrFact. Send 0 to remove one from front
            return s.Substring(s.Length - charCount);
        }

        private static string DataCharactersStart(string s, int startIndex, int length = 5)
        {
            //returns end characters of string plus corrFact. Send 0 to remove one from front
            return s.Substring(startIndex, length);
        }

        private static bool IsNumeric(string s)
        {
            try
            {
                double temp = float.Parse(s, CultureInfo.InvariantCulture.NumberFormat);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string ExtractDate(string fullText)
        {
            //    https://stackoverflow.com/questions/14917203/finding-if-a-string-contains-a-date-and-time
            Regex rx = new Regex(@"\d{2}\/\d{2}\/\d{4}", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            MatchCollection matches = rx.Matches(fullText);

            return (matches[0].Value.Length > 0 ? matches[0].Value : "N/A");
        }

        public static string ExtractFuelBlend(string fullText)
        {
            PdfDataTags.BookEnd bookEnd = new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11);
            TableRow blendRow = ExtractString(fullText, bookEnd);

            return blendRow.Columns[1].Value;
        }

        private static bool IsContained(string s, string match)
        {

            return s.Contains(match) ? true : false;
        }
    }
}
