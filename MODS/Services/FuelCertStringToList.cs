using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Services
{
    public class FuelCertStringToList
    {
        #region warning messages
        private static readonly string analysisWarning = "! Analysis method mismatch between fuel data and record !";
        private static readonly string lowerWarning = "! Lower limit mismatch between fuel data and record !";
        private static readonly string upperWarning = "! Upper limit mismatch between fuel data and record !";
        private static readonly string noWarning = "Success";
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
                if (!line.Contains(bookEnd.StrMiddle))
                {
                    comment += analysisWarning;
                }
                //if line doesn't contain the correct limit and the limit is realistic
                if (!line.Contains(Convert.ToString(bookEnd.LimMin)))
                {
                    comment += bookEnd.LimMin > nullEntry ? lowerWarning : string.Empty;
                }
                if (!line.Contains(Convert.ToString(bookEnd.LimMax)))
                {
                    comment += bookEnd.LimMax > nullEntry ? upperWarning : string.Empty;
                }
                //strip out data, reusing line
                line = DataCharacters(line, bookEnd);
            }
            //confirm good data
            if (comment == string.Empty)
            {
                comment += noWarning;
            }

			TableRow row = new TableRow
			{
				Columns = new List<TableColumn>
				{
					new TableColumn {Value = bookEnd.Column},
					new TableColumn {Value = line},
					new TableColumn {Value = comment}
				}
			};

            return new TableRow
            {
                Columns = new List<TableColumn>
                {
                    new TableColumn{Value = bookEnd.Column},
                    new TableColumn{Value = line, Input = true},
                    new TableColumn{Value = comment}
                }
            };
        }

        private static string DataCharacters(string s, PdfDataTags.BookEnd bookEnd)
        {
            return s.Substring(s.Length - (bookEnd.Chars + 1));
        }
    }
}
