using System.Collections.Generic;

namespace MODS.Utils.DataViewerUtils
{
    public static class TableLists
    {
        #region fuelData
        public static List<(int, bool, List<int>, string)> fuelDataHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (1, true, null, "<input type=\"text\" title=\"###REPLACETIT###\" value=\"###REPLACE###\" size=\"6\" name=\"pdfData[###INDEX###]\" />")
        };
        #endregion
    }
}