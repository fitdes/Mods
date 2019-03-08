namespace MODS.Tools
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
	}
}
