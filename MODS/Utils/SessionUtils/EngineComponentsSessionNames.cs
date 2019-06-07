namespace MODS.Utils.SessionUtils
{
	public static class EngineComponentsSessionNames
	{
		#region boost
		private static readonly string boostBaseString = "newBoost_";
		public static readonly string boostType = boostBaseString + "boostingType";
		public static readonly string boostManufacturer = boostBaseString + "manufacturer";
		public static readonly string boostCustomerPn = boostBaseString + "customerPn";
		public static readonly string boostManufacturerPn = boostBaseString + "manufacturerPn";
		public static readonly string boostSerialNo = boostBaseString + "serialNo";
		#endregion
		#region cam
		private static readonly string camBaseString = "newCam_";
		public static readonly string camType = camBaseString + "type";
		public static readonly string camPartNo = camBaseString + "partNo";
		public static readonly string camDescription = camBaseString + "description";
		public static readonly string camSerialNo = camBaseString + "serialNo";
		public static readonly string camDuration = camBaseString + "duration";
		public static readonly string camMaxLift = camBaseString + "maxLift";
		public static readonly string camProfileName = camBaseString + "profileName";
		#endregion
		#region head
		private static readonly string headBaseString = "newHead_";
		public static readonly string headManufacturer = headBaseString + "manufacturer";
		public static readonly string headPartNo = headBaseString + "partNo";
		public static readonly string headDescription = headBaseString + "description";
		public static readonly string headSerialNo = headBaseString + "serialNo";
		public static readonly string headChamberVol = headBaseString + "chamberVol"; // + i
		#endregion
		#region inj
		private static readonly string injBaseString = "newInj_";
		public static readonly string injType = injBaseString + "type";
		public static readonly string injManufacturer = injBaseString + "manufacturer";
		public static readonly string injPartNo = injBaseString + "partNo";
		public static readonly string injSerialNo = injBaseString + "serialNo";
		public static readonly string injNozzelCnt = injBaseString + "nozzelCnt";
		public static readonly string injQStatRefPress = injBaseString + "qStatRefPress";
		public static readonly string injMaxPress = injBaseString + "maxPress";
		#endregion
		#region piston
		private static readonly string pistonBaseString = "newPiston_";
		public static readonly string pistonManufacturer = pistonBaseString + "manufacturer";
		public static readonly string pistonPartNo = pistonBaseString + "partNo";
		public static readonly string pistonDescription = pistonBaseString + "description";
		public static readonly string pistonSerialNo = pistonBaseString + "serialNo";
		public static readonly string pistonCreviceVol = pistonBaseString + "creviceVol";
		public static readonly string pistonButtGap = pistonBaseString + "buttGap";
		public static readonly string pistonCylVol = pistonBaseString + "cylVol";
		public static readonly string pistonRingGap = pistonBaseString + "ringGap";
		public static readonly string pistonCylNum = pistonBaseString + "cylNum";
		#endregion
		#region oil
		private static readonly string oilBaseString = "newOil_";
		public static readonly string oilManufacturer = oilBaseString + "manufacturer";
		public static readonly string oilRange = oilBaseString + "range";
		public static readonly string oilGrade = oilBaseString + "grade";
		public static readonly string oilDataSheetName = oilBaseString + "datSheetName";
		#endregion
		#region coolant
		private static readonly string coolantBaseString = "newCoolant_";
		public static readonly string coolantType = coolantBaseString + "type";
		public static readonly string coolantProductCode = coolantBaseString + "productCode";
		#endregion
	}
}