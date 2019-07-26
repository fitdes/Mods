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

        #region newInj
        public static List<string> newInjUpdateHeaders = new List<string> { "Link", "Inj Type", "Manufacturer", "Part No" };
        public static List<string> newInjUpdateColumns = new List<string> { "InjTypeId", "InjType", "Manufacturer", "InjPartNo" };
        public static List<string> newInjUpdateValues = new List<string> { "InjTypeId", "InjType1", "Manufacturer.Manufacturer1", "InjPartNo" };
        public static List<string> newInjEditHeaders = new List<string> { "Link", "Inj Type", "Manufacturer", "Part No", "Serial No", "Date Added" };
        public static List<string> newInjEditColumns = new List<string> { "InjId", "InjType", "Manufacturer1", "InjPartNo", "InjSn",
            "InjAdded" };
        public static List<string> newInjEditValues = new List<string> { "InjId", "InjType.InjType1", "InjType.Manufacturer.Manufacturer1",
            "InjType.InjPartNo", "InjSn", "InjAdded" };
        public static readonly string newInjUpdateDefaultSortCol = "InjTypeId";
        public static readonly string newInjUpdateDefaultSortValue = "DESC";
        public static readonly string newInjEditDefaultSortCol = "InjAdded";
        public static readonly string newInjEditDefaultSortValue = "DESC";
        public static List<(int, bool, List<int>, string)> newInjUpdateHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewInjector/upd/###REPLACE###\">Create<a />")
        };
        public static List<(int, bool, List<int>, string)> newInjEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewInjector/edt/###REPLACE###\">Edit<a />")
        };
        #endregion

        #region newCoolant
        public static List<string> newCoolantEditHeaders = new List<string> { "Link", "Coolant Type", "Product Code" };
        public static List<(int, bool, List<int>, string)> newCoolantEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewCoolant/edt/###REPLACE###\">Edit<a />")
        };
        #endregion

        #region newOil
        public static List<string> newOilEditHeaders = new List<string> { "Link", "Manufacturer", "Range", "Grade" };
        public static List<string> newOilEditColumns = new List<string> { "OilTypeId", "OilManufacturer", "OilRange", "OilGrade" };
        public static List<string> newOilEditValues = new List<string> { "OilTypeId", "OilManufacturer", "OilRange", "OilGrade" };
        public static readonly string newOilEditDefaultSortCol = "OilManufacturer";
        public static readonly string newOilEditDefaultSortValue = "DESC";
        public static List<(int, bool, List<int>, string)> newOilEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewOil/edt/###REPLACE###\">Edit<a />")
        };
        #endregion
    }
}