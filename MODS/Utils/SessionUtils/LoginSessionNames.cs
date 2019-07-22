namespace MODS.Utils.SessionUtils
{
	public static class LoginSessionNames
	{
		private static readonly string baseString = "loginData_";
		public static readonly string accessLevels = baseString + "accessLevels";
		public static readonly string accessLevelInt = baseString + "accessLevelInt";
		public static readonly string accessLevelString = baseString + "accessLevelString";
		public static readonly string userName = baseString + "userName";
		public static readonly string name = baseString + "name";
		public static readonly string email = baseString + "email";
		public static readonly string loggedIn = baseString + "loggedIn";
		public static readonly string loginRedirectToken = baseString + "loginRedirectToken";
		public static readonly string safari = baseString + "safari";
		public static readonly string browserType = baseString + "browserType";
		public static readonly string firstTimePasswordReset = baseString + "firstTimePasswordReset";
		public static readonly string firstTimeUserName = baseString + "firstTimeUserName";

		//public static readonly string
	}
}