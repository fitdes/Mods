using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MODS.FormsTablesLib;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.FormUtils
{
    public static class IPDetector
    {
        public static string thisCell(TestEngContext context, string condition1)
        {
            string selectedValue = null;
            try
            {
                string[] ip = condition1.Split('.');

                string cellId = string.Empty;

                // check if on testcell network
                if (ip[0] == "10" && ip[1] == "147" && ip[2] == "210" && Convert.ToInt16(ip[3]) < 130)
                {
                    cellId = ip[ip.Length - 1];
                }
                // dev
                else
                {
                    cellId = "0";
                }

                if (cellId.Length > 1)
                {
                    if (cellId.Length > 2)
                    {
                        cellId = cellId.Substring(0, 2);
                    }
                    else
                    {
                        cellId = cellId.Substring(0, 1);
                    }
                    selectedValue = context.LocationType
                        .Where(x => x.LocationTypeId == Convert.ToInt16(cellId))
                        .Single()
                        .LocationType1;
                }
                else
                {
                    selectedValue = "Cell01";
                }
            }
            catch (Exception)
            {
                selectedValue = "Cell99";
            }
            return selectedValue;
        }
    }
}
