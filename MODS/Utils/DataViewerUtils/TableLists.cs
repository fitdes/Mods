using System.Collections.Generic;

namespace MODS.Utils.DataViewerUtils
{
	public static class TableLists
	{
		#region eng
		public static List<string> engHeaders = new List<string> { "Engine Number", "Description", "Project", "Location", "Author", "Date Updated",
			"Engine Type", "Cylinders", "Capacity (cm\xB3)", "Bore (mm)", "Stroke (mm)", "Crank Offset (\xB0)", "Crank Thr. (mm)", "Rod Length (mm)",
			"Comp. Ratio" };
		public static List<string> engColumns = new List<string> { "EngNumb", "EngDesc", "Project", "Location", "Author", "EngUpdated", "EngType",
			"CylNo", "Capacity", "Bore", "Stroke", "CrankOffset", "CrankThrow", "RodLength", "Cr"};
		public static List<string> engValues = new List<string> { "EngNumb", "EngDesc", "(Project.ProjectCode + \" \" + Project.EngineType)",
			"LocationType.LocationType1", "(Employee.LastName + \", \" + Employee.FirstName)", "EngUpdated", "EngType.EngType1", "CylNo", "Capacity",
			"Bore", "Stroke", "CrankOffset", "CrankThrow", "RodLength", "Cr" };
		public static readonly string engDefaultSortCol = "EngUpdated";
		public static readonly string engDefaultSortValue = "DESC";
		#endregion
		#region engUpdate/Edit
		public static List<string> engUpdateEditHeaders = new List<string> { "Link", "Engine Number", "Description", "Project", "Location", "Author",
			"Date Updated" };
		public static List<string> engUpdateEditColumns = new List<string> { "EngId", "EngNumb", "EngDesc", "Project", "Location", "Author", "EngUpdated" };
		public static List<string> engUpdateEditValues = new List<string> { "EngId", "EngNumb", "EngDesc",
			"(Project.ProjectCode + \" \" + Project.EngineType)", "LocationType.LocationType1", "(Employee.LastName + \", \" + Employee.FirstName)",
			"EngUpdated" };
		public static readonly string engUpdateEditDefaultSortCol = "EngUpdated";
		public static readonly string engUpdateEditDefaultSortValue = "DESC";
		public static List<List<string>> engUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"EngineConfigurationForm/upd/###REPLACE###\">Update<a />" }
		};
		public static List<List<string>> engEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"EngineConfigurationForm/edt/###REPLACE###\">Edit<a />" }
		};
		#endregion
		#region fuelData
		public static List<List<string>> fuelDataHtmlElements = new List<List<string>>
		{
			new List<string> { "1", "<input type=\"text\" name=\"fuelTableData[###INDEX###].Value\" value=\"###REPLACE###\" size=\"7\">" }
		};
		#endregion
		#region newBoost
		public static List<string> newBoostUpdateHeaders = new List<string> { "Link", "Boosting Type", "Manufacturer", "Customer PN",
			"Manufacturer PN" };
		public static List<string> newBoostUpdateColumns = new List<string> { "TurbTypeId", "BoostingType", "Manufacturer",	"CustomerPn",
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
		public static List<List<string>> newBoostUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewBoost/upd/###REPLACE###\">Create<a />" }
		};
		public static List<List<string>> newBoostEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewBoost/edt/###REPLACE###\">Edit<a />" }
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
		public static List<List<string>> newCamUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewCam/upd/###REPLACE###\">Create<a />" }
		};
		public static List<List<string>> newCamEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewCam/edt/###REPLACE###\">Edit<a />" }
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
		public static List<List<string>> newHeadUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewHead/upd/###REPLACE###\">Create<a />" }
		};
		public static List<List<string>> newHeadEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewHead/edt/###REPLACE###\">Edit<a />" }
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
		public static List<List<string>> newPistonUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewPiston/upd/###REPLACE###\">Create<a />" }
		};
		public static List<List<string>> newPistonEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewPiston/edt/###REPLACE###\">Edit<a />" }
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
		public static List<List<string>> newInjUpdateHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewInjector/upd/###REPLACE###\">Create<a />" }
		};
		public static List<List<string>> newInjEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewInjector/edt/###REPLACE###\">Edit<a />" }
		};
		#endregion
		#region newCoolant
		public static List<string> newCoolantEditHeaders = new List<string> { "Link", "Coolant Type", "Coolant Ratio", "Product Code" };
		public static List<string> newCoolantEditColumns = new List<string> { "CoolantTypeId", "CoolantType1", "CoolantRatio", "ProductCode" };
		public static List<string> newCoolantEditValues = new List<string> { "CoolantTypeId", "CoolantType1", "CoolantRatio", "ProductCode" };
		public static readonly string newCoolantEditDefaultSortCol = "CoolantType1";
		public static readonly string newCoolantEditDefaultSortValue = "DESC";
		public static List<List<string>> newCoolantEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewCoolant/edt/###REPLACE###\">Edit<a />" }
		};
		#endregion
		#region newOil
		public static List<string> newOilEditHeaders = new List<string> { "Link", "Manufacturer", "Range", "Grade" };
		public static List<string> newOilEditColumns = new List<string> { "OilTypeId", "OilManufacturer", "OilRange", "OilGrade" };
		public static List<string> newOilEditValues = new List<string> { "OilTypeId", "OilManufacturer", "OilRange", "OilGrade" };
		public static readonly string newOilEditDefaultSortCol = "OilManufacturer";
		public static readonly string newOilEditDefaultSortValue = "DESC";
		public static List<List<string>> newOilEditHtmlElements = new List<List<string>>
		{
			new List<string> { "0", "<a class=\"tablelink\" href=\"NewOil/edt/###REPLACE###\">Edit<a />" }
		};
		#endregion
	}
}