using System.Collections.Generic;

namespace MODS.Services
{
	public class ListComparison
	{
		public bool Compare (List<string> list1, List<string> list2)
		{
			bool token = false;
			for (int i = 0; i < list1.Count; i++)	//lists must be same length
			{
				if (list1[i] != list2[i])
				{
					token = true;
				}
			}
			return token;	//return token = true if any equivalent list values are not equal
		}
	}
}
