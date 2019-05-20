using Microsoft.AspNetCore.Mvc.ModelBinding;
using MODS.Utils.TestEngDb;
using System.Collections.Generic;

namespace MODS.Utils.EngineConfigurationUtils
{
	public static class ECFInjType
	{
		public static void InjType(List<InjType> injList, string injType, ModelStateDictionary modelState)
		{
			for (int i = 0; i < injList.Count; i++)
			{
				injList[i].InjType1 = injType;
				modelState.Remove("newInjType[" + i + "].InjType1");
			}
		}
	}
}