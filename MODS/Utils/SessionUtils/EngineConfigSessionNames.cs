namespace MODS.Utils.SessionUtils
{
	public static class EngineConfigSessionNames
	{
		private static readonly string baseString = "engineConfig_";
		#region id
		public static readonly string engId = baseString + "engId";
		public static readonly string oilId = baseString + "oilId";
		public static readonly string coolantId = baseString + "coolantId";
		public static readonly string turbConfigId = baseString + "turbConfigId";
		public static readonly string camConfigId = baseString + "camConfigId";
		public static readonly string headConfigId = baseString + "headConfigId";
		public static readonly string injConfigId = baseString + "injConfigId";
		public static readonly string pistonConfigId = baseString + "pistonConfigId";
		#endregion
		#region eng
		public static readonly string engNumber = baseString + "engNumber";
		public static readonly string engDescription = baseString + "description";
		public static readonly string engCylNo = baseString + "cylNo";
		public static readonly string engBore = baseString + "bore";
		public static readonly string engStroke = baseString + "stroke";
		public static readonly string engRodLength = baseString + "rodLength";
		public static readonly string engCrankThrow = baseString + "crankThrow";
		public static readonly string engCR = baseString + "cR";
		public static readonly string engCrankOffset = baseString + "crankOffset";
		public static readonly string engPinOffset = baseString + "pinOffset";
		public static readonly string engCapacity = baseString + "capacity";
		#endregion
		#region oil
		private static readonly string oilPartString = "oil_";
		#endregion
		#region coolant
		private static readonly string coolantPartString = "coolant_";
		#endregion
		#region turbo
		private static readonly string turboPartString = "turbo_";
		public static readonly string turboLoc = baseString + turboPartString + "location";
		#endregion
		#region cam
		private static readonly string camPartString = "cam_";
		public static readonly string camLoc = baseString + camPartString + "location";
		public static readonly string camMop = baseString + camPartString + "mop";
		#endregion
		#region head
		private static readonly string headPartString = "head_";
		public static readonly string headLoc = baseString + headPartString + "location";   // + i
		#endregion
		#region inj
		private static readonly string injPartString = "inj_";
		public static readonly string injLoc = baseString + injPartString + "location";
		#endregion
		#region piston
		private static readonly string pistonPartString = "piston_";
		public static readonly string pistonLoc = baseString + pistonPartString + "location";
		#endregion
	}
}
