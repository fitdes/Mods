using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;

namespace MODS.Utils.ETSCheckerUtils
{
    public class ExcelDataUtils
    {
        public static List<List<string>> deleteEmptyRows(List<List<string>> data, List<int> indexes)
        {
            for (int i = 0; i < data.Count(); i++)
            {
                List<string> temprow = new List<string>();
                for (int x = 0; x < data[i].Count(); x++)
                {
                    if (indexes.Contains(x))
                    {
                        temprow.Add(data[i][x]);
                    }
                }

                //if (row[1] == "" && row[2] == "" && row[4] == "" && row[5] == "")
                if (temprow.All(x => x == ""))
                {
                    data.RemoveAt(i);
                    i = i - 1;
                }
            }
            return data;
        }

        public static DataTable getSheetDT(string sheetName, DataSet ds)
        {
            DataTable dt = new DataTable();
            foreach (DataTable table in ds.Tables)
            {
                if (table.TableName.Contains(sheetName))
                {
                    dt = table;
                    return dt;
                }
            }
            return ds.Tables[0];
        }
    }
}
