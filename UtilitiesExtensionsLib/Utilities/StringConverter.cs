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
		public static string Col(string dataType)
		{
			switch (dataType)
			{
				case "EngNumb":
					dataType = "Engine Number";
					break;
				case "EngDesc":
					dataType = "Description";
					break;
				case "Project.ProjectCode Project.EngineType":
					dataType = "Project";
					break;
				case "LocationType.LocationType1":
					dataType = "Location";
					break;
				case "Employee.LastName Employee.FirstName":
					dataType = "Author";
					break;
				case "EngUpdated":
					dataType = "Date Updated";
					break;
				case "EngType.EngType1":
					dataType = "Engine Type";
					break;
				case "Capacity":
					dataType = "Capacity (cm\xB3)";
					break;
				case "CylNo":
					dataType = "Cylinders";
					break;
				case "Bore":
					dataType = "Bore (mm)";
					break;
				case "Stroke":
					dataType = "Stroke (mm)";
					break;
				case "CrankOffset":
					dataType = "Crank Offset (\xB0)";
					break;
				case "CrankThrow":
					dataType = "Crank Throw (mm)";
					break;
				case "RodLength":
					dataType = "Rod Length (mm)";
					break;
				case "Cr":
					dataType = "Compression Ratio";
					break;
				case "BoostingType.BoostingType1":
				case "TurbType.BoostingType.BoostingType1":
					dataType = "Boosting Type";
					break;
				case "Manufacturer.Manufacturer1":
				case "TurbType.Manufacturer.Manufacturer1":
					dataType = "Manufacturer";
					break;
				case "CustomerPn":
				case "TurbType.CustomerPn":
					dataType = "Customer Part No";
					break;
				case "ManufacturerPn":
				case "TurbType.ManufacturerPn":
					dataType = "Manufacturer Part No";
					break;
				case "TurbSn":
					dataType = "Serial No";
					break;
				case "TurbAdded":
					dataType = "Date Added";
					break;
				case "CamType1":
				case "CamType.CamType1":
					dataType = "Cam Type";
					break;
				case "CamTypeDesc":
				case "CamType.CamTypeDesc":
					dataType = "Cam Type";
					break;
				case "CamPartNo":
				case "CamType.CamPartNo":
					dataType = "Part No";
					break;
				case "CamSn":
					dataType = "Serial No";
					break;
				case "CamAdded":
					dataType = "Date Added";
					break;
				default:
					break;
			}
			return dataType;
		}
	}
}