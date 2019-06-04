namespace UtilitiesExtensionsLib.Utilities
{
	public static class StringConverter
	{
		//used to display access level in full (ie. not an abbreviation eg. admin --> administrator)
		public static string AccessLevel(string accessLevel)
		{
			switch (accessLevel)
			{
				case "Tech":
					accessLevel = "Technician";
					break;
				case "Eng":
					accessLevel = "Engineer";
					break;
				case "Cell":
					accessLevel = "TestCell";
					break;
				case "Calib":
					accessLevel = "Calibration";
					break;
				case "Admin":
					accessLevel = "Administrator";
					break;
			}
			return accessLevel;
		}
		public static string Col(string val)
		{
			switch (val)
			{
				case "EngNumb":
					val = "Engine Number";
					break;
				case "EngDesc":
					val = "Description";
					break;
				case "Project.ProjectCode Project.EngineType":
					val = "Project";
					break;
				case "LocationType.LocationType1":
					val = "Location";
					break;
				case "Employee.LastName Employee.FirstName":
					val = "Author";
					break;
				case "EngUpdated":
					val = "Date Updated";
					break;
				case "EngType.EngType1":
					val = "Engine Type";
					break;
				case "Capacity":
					val = "Capacity (cm\xB3)";
					break;
				case "CylNo":
					val = "Cylinders";
					break;
				case "Bore":
					val = "Bore (mm)";
					break;
				case "Stroke":
					val = "Stroke (mm)";
					break;
				case "CrankOffset":
					val = "Crank Offset (\xB0)";
					break;
				case "CrankThrow":
					val = "Crank Throw (mm)";
					break;
				case "RodLength":
					val = "Rod Length (mm)";
					break;
				case "Cr":
					val = "Compression Ratio";
					break;
				case "BoostingType.BoostingType1":
				case "TurbType.BoostingType.BoostingType1":
					val = "Boosting Type";
					break;
				case "Manufacturer.Manufacturer1":
				case "TurbType.Manufacturer.Manufacturer1":
				case "HeadType.Manufacturer.Manufacturer1":
				case "PistonType.Manufacturer.Manufacturer1":
				case "InjType.Manufacturer.Manufacturer1":
					val = "Manufacturer";
					break;
				case "CustomerPn":
				case "TurbType.CustomerPn":
					val = "Customer Part No";
					break;
				case "ManufacturerPn":
				case "TurbType.ManufacturerPn":
					val = "Manufacturer Part No";
					break;
				case "TurbSn":
					val = "Serial No";
					break;
				case "TurbAdded":
				case "CamAdded":
				case "HeadAdded":
				case "PistonAdded":
					val = "Date Added";
					break;
				case "CamType1":
				case "CamType.CamType1":
					val = "Cam Type";
					break;
				case "CamTypeDesc":
				case "CamType.CamTypeDesc":
					val = "Description";
					break;
				case "CamPartNo":
				case "CamType.CamPartNo":
					val = "Part No";
					break;
				case "CamSn":
					val = "Serial No";
					break;
				case "HeadTypeDesc":
				case "HeadType.HeadTypeDesc":
					val = "Description";
					break;
				case "HeadPartNo":
				case "HeadType.HeadPartNo":
					val = "Part No";
					break;
				case "HeadSn":
					val = "Serial No";
					break;
				case "PistonTypeDesc":
				case "PistonType.PistonTypeDesc":
					val = "Description";
					break;
				case "PistonPartNo":
				case "PistonType.PistonPartNo":
					val = "Part No";
					break;
				case "PistonSn":
					val = "Serial No";
					break;
				case "InjType1":
				case "InjType.InjType1":
					val = "Inj Type";
					break;
				case "InjPartNo":
				case "InjType.InjPartNo":
					val = "Part No";
					break;
				case "InjSn":
					val = "Serial No";
					break;
				case "OilManufacturer":
					val = "Manufacturer";
					break;
				case "OilRange":
					val = "Range";
					break;
				case "OilGrade":
					val = "Grade";
					break;
				case "CoolantType1":
					val = "Coolant Type";
					break;
				case "CoolantRatio":
					val = "Coolant Ratio";
					break;
				case "ProductCode":
					val = "Product Code";
					break;
				default:
					break;
			}
			return val;
		}
	}
}