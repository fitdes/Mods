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
		public static readonly string engProject = baseString + "project";
		public static readonly string engNumber = baseString + "engNumber";
		public static readonly string engDescription = baseString + "description";
		public static readonly string engCylNum = baseString + "cylNum";
		public static readonly string engType = baseString + "type";
		public static readonly string engLocation = baseString + "location";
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
		public static readonly string oilManufacturer = baseString + oilPartString + "manufacturer";
		public static readonly string oilRange = baseString + oilPartString + "range";
		public static readonly string oilGrade = baseString + oilPartString + "grade";
		#endregion
		#region coolant
		private static readonly string coolantPartString = "coolant_";
		public static readonly string coolantType = baseString + coolantPartString + "type";
		public static readonly string coolantRatio = baseString + coolantPartString + "ratio";
		#endregion
		#region turbo
		private static readonly string boostPartString = "boost_";
		public static readonly string boostLoc = baseString + boostPartString + "location";
		public static readonly string boostType = baseString + boostPartString + "type";
		public static readonly string boostManufacturer = baseString + boostPartString + "manufacturer";
		public static readonly string boostCustomerPn = baseString + boostPartString + "customerPn";
		public static readonly string boostManufacturerPn = baseString + boostPartString + "manufacturerPn";
		public static readonly string boostSerialNo = baseString + boostPartString + "serialNo";
		#endregion
		#region cam
		private static readonly string camPartString = "cam_";
		public static readonly string camLoc = baseString + camPartString + "location";
		public static readonly string camMop = baseString + camPartString + "mop";
		public static readonly string camType = baseString + camPartString + "type";
		public static readonly string camPartNo = baseString + camPartString + "partNo";
		public static readonly string camSerialNo = baseString + camPartString + "serialNo";
		#endregion
		#region head
		private static readonly string headPartString = "head_";
		public static readonly string headLoc = baseString + headPartString + "location";
		public static readonly string headManufacturer = baseString + headPartString + "manufacturer";
		public static readonly string headPartNo = baseString + headPartString + "partNo";
		public static readonly string headSerialNo = baseString + headPartString + "serialNo";
		#endregion
		#region inj
		private static readonly string injPartString = "inj_";
		public static readonly string injType = baseString + injPartString + "type";
		public static readonly string injLoc = baseString + injPartString + "location";
		public static readonly string injManufacturer = baseString + injPartString + "manufacturer";
		public static readonly string injPartNo = baseString + injPartString + "partNo";
		public static readonly string injSerialNo = baseString + injPartString + "serialNo";
		#endregion
		#region piston
		private static readonly string pistonPartString = "piston_";
		public static readonly string pistonLoc = baseString + pistonPartString + "location";
		public static readonly string pistonManufacturer = baseString + pistonPartString + "manufacturer";
		public static readonly string pistonPartNo = baseString + pistonPartString + "partNo";
		public static readonly string pistonSerialNo = baseString + pistonPartString + "serialNo";
		#endregion
	}
}
