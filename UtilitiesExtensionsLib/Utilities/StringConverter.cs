namespace UtilitiesExtensionsLib.Utilities
{
	public class StringConverter
	{
		//used to display access level in full (ie. not an abbreviation eg. admin --> administrator)
		public string AccessLevel(string accessLevel)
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
		public string EngineConfig(string dataType)
		{
			switch (dataType)
			{
				case "engNumb":
					dataType = "Engine Number";
					break;
				case "engDesc":
					dataType = "Description";
					break;
				case "projectCode":
					dataType = "Project";
					break;
				case "locationType":
					dataType = "Location";
					break;
				case "lastName":
					dataType = "Author";
					break;
				case "engUpdated":
					dataType = "Date Updated";
					break;
				case "engType":
					dataType = "Engine Type";
					break;
				case "capacity":
					dataType = "Capacity (cm\xB3)";
					break;
				case "cylNo":
					dataType = "Cylinders";
					break;
				case "bore":
					dataType = "Bore (mm)";
					break;
				case "stroke":
					dataType = "Stroke (mm)";
					break;
				case "crankOffset":
					dataType = "Crank Offset (\xB0)";
					break;
				case "rodLength":
					dataType = "Rod Length (mm)";
					break;
				case "cr":
					dataType = "Compression Ratio";
					break;
				default:
					break;
			}
			return dataType;
		}
	}
}