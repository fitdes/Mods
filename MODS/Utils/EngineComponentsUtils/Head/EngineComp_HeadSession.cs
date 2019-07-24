using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.EngineComponentsUtils.Head
{
	public static class EngineComp_HeadSession
	{
		public static void HeadType(HeadType headType)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headManufacturer, headType.Manufacturer.Manufacturer1);
			if (headType.HeadTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.headDescription, headType.HeadTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headPartNo, headType.HeadPartNo);
		}
		public static void Head(TestEngDb.Head head)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headManufacturer, head.HeadType.Manufacturer.Manufacturer1);
			if (head.HeadType.HeadTypeDesc != null)
				http.HttpContext.Session.SetString(EngineComponentsSessionNames.headDescription, head.HeadType.HeadTypeDesc);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headPartNo, head.HeadType.HeadPartNo);
			http.HttpContext.Session.SetString(EngineComponentsSessionNames.headSerialNo, head.HeadSn);
		}
		public static int HeadMeas(HeadMeas headMeas)
		{
			HttpContextAccessor http = new HttpContextAccessor();
			int cylNo = 0;
			for (int i = 1; i <= 12; i++)
			{
				var chamberVol = headMeas.GetType().GetProperty("ChamberVol" + i).GetValue(headMeas, null);
				if (chamberVol != null)
				{
					http.HttpContext.Session.SetString(EngineComponentsSessionNames.headChamberVol + i, chamberVol.ToString());
					cylNo++;
				}
			}
			return cylNo;
		}
	}
}