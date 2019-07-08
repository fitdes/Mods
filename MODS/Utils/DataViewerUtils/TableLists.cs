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

        #region newBoost
        public static List<string> newBoostUpdateHeaders = new List<string> { "Link", "Boosting Type", "Manufacturer", "Customer PN",
            "Manufacturer PN" };
        public static List<string> newBoostUpdateColumns = new List<string> { "TurbTypeId", "BoostingType", "Manufacturer", "CustomerPn",
            "ManufacturerPn" };
        public static List<string> newBoostUpdateValues = new List<string> { "TurbTypeId", "BoostingType.BoostingType1", "Manufacturer.Manufacturer1",
            "CustomerPn", "ManufacturerPn" };
        public static List<string> newBoostEditHeaders = new List<string> { "Link", "Boosting Type", "Manufacturer", "Customer PN",
            "Manufacturer PN", "Serial No", "Date Added" };
        public static List<string> newBoostEditColumns = new List<string> { "TurbId", "BoostingType", "Manufacturer", "CustomerPn",
            "ManufacturerPn", "TurbSn", "TurbAdded" };
        public static List<string> newBoostEditValues = new List<string> { "TurbId", "TurbType.BoostingType.BoostingType1",
            "TurbType.Manufacturer.Manufacturer1", "TurbType.CustomerPn", "TurbType.ManufacturerPn", "TurbSn", "TurbAdded" };
        public static readonly string newBoostUpdateDefaultSortCol = "TurbTypeId";
        public static readonly string newBoostUpdateDefaultSortValue = "DESC";
        public static readonly string newBoostEditDefaultSortCol = "TurbAdded";
        public static readonly string newBoostEditDefaultSortValue = "DESC";
        public static List<(int, bool, List<int>, string)> newBoostUpdateHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewBoost/upd/###REPLACE###\">Create<a />")
        };
        public static List<(int, bool, List<int>, string)> newBoostEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewBoost/edt/###REPLACE###\">Edit<a />")
        };
        #endregion

        #region newCam
        public static List<string> newCamUpdateHeaders = new List<string> { "Link", "Cam Type", "Description", "Part No" };
        public static List<string> newCamUpdateColumns = new List<string> { "CamTypeId", "CamType1", "CamTypeDesc", "CamPartNo" };
        public static List<string> newCamUpdateValues = new List<string> { "CamTypeId", "CamType1", "CamTypeDesc", "CamPartNo" };
        public static List<string> newCamEditHeaders = new List<string> { "Link", "Cam Type", "Description", "Part No", "Serial No", "Date Added" };
        public static List<string> newCamEditColumns = new List<string> { "CamId", "CamType1", "CamTypeDesc", "CamPartNo", "CamSn", "CamAdded" };
        public static List<string> newCamEditValues = new List<string> { "CamId", "CamType.CamType1", "CamType.CamTypeDesc", "CamType.CamPartNo",
            "CamSn", "CamAdded" };
        public static readonly string newCamUpdateDefaultSortCol = "CamTypeId";
        public static readonly string newCamUpdateDefaultSortValue = "DESC";
        public static readonly string newCamEditDefaultSortCol = "CamAdded";
        public static readonly string newCamEditDefaultSortValue = "DESC";
        public static List<(int, bool, List<int>, string)> newCamUpdateHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewCam/upd/###REPLACE###\">Create<a />")
        };
        public static List<(int, bool, List<int>, string)> newCamEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewCam/edt/###REPLACE###\">Edit<a />")
        };
        #endregion

        #region newHead
        public static List<string> newHeadUpdateHeaders = new List<string> { "Link", "Manufacturer", "Description", "Part No" };
        public static List<string> newHeadUpdateColumns = new List<string> { "HeadTypeId", "Manufacturer", "HeadTypeDesc", "HeadPartNo" };
        public static List<string> newHeadUpdateValues = new List<string> { "HeadTypeId", "Manufacturer.Manufacturer1", "HeadTypeDesc", "HeadPartNo" };
        public static List<string> newHeadEditHeaders = new List<string> { "Link", "Manufacturer", "Description", "Part No", "Serial No", "Date Added" };
        public static List<string> newHeadEditColumns = new List<string> { "HeadId", "Manufacturer1", "HeadTypeDesc", "HeadPartNo", "HeadSn",
            "HeadAdded" };
        public static List<string> newHeadEditValues = new List<string> { "HeadId", "HeadType.Manufacturer.Manufacturer1", "HeadType.HeadTypeDesc",
            "HeadType.HeadPartNo", "HeadSn", "HeadAdded" };
        public static readonly string newHeadUpdateDefaultSortCol = "HeadTypeId";
        public static readonly string newHeadUpdateDefaultSortValue = "DESC";
        public static readonly string newHeadEditDefaultSortCol = "HeadAdded";
        public static readonly string newHeadEditDefaultSortValue = "DESC";
        public static List<(int, bool, List<int>, string)> newHeadUpdateHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewHead/upd/###REPLACE###\">Create<a />")
        };
        public static List<(int, bool, List<int>, string)> newHeadEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewHead/edt/###REPLACE###\">Edit<a />")
        };
        #endregion

        #region newPiston
        public static List<string> newPistonUpdateHeaders = new List<string> { "Link", "Manufacturer", "Description", "Part No" };
        public static List<string> newPistonUpdateColumns = new List<string> { "PistonTypeId", "Manufacturer", "PistonTypeDesc", "PistonPartNo" };
        public static List<string> newPistonUpdateValues = new List<string> { "PistonTypeId", "Manufacturer.Manufacturer1", "PistonTypeDesc", "PistonPartNo" };
        public static List<string> newPistonEditHeaders = new List<string> { "Link", "Manufacturer", "Description", "Part No", "Serial No", "Date Added" };
        public static List<string> newPistonEditColumns = new List<string> { "PistonId", "Manufacturer1", "PistonTypeDesc", "PistonPartNo", "PistonSn",
            "PistonAdded" };
        public static List<string> newPistonEditValues = new List<string> { "PistonId", "PistonType.Manufacturer.Manufacturer1", "PistonType.PistonTypeDesc",
            "PistonType.PistonPartNo", "PistonSn", "PistonAdded" };
        public static readonly string newPistonUpdateDefaultSortCol = "PistonTypeId";
        public static readonly string newPistonUpdateDefaultSortValue = "DESC";
        public static readonly string newPistonEditDefaultSortCol = "PistonAdded";
        public static readonly string newPistonEditDefaultSortValue = "DESC";
        public static List<(int, bool, List<int>, string)> newPistonUpdateHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewPiston/upd/###REPLACE###\">Create<a />")
        };
        public static List<(int, bool, List<int>, string)> newPistonEditHtmlElements = new List<(int, bool, List<int>, string)>
        {
            (0, true, null, "<a class=\"formTableLink\" href=\"NewPiston/edt/###REPLACE###\">Edit<a />")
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