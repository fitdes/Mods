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
                string cellId = ip[ip.Length - 1];

                // dev
                if (cellId.Length == 1)
                {
                    cellId = "999";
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
                    selectedValue = "Cell07";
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
