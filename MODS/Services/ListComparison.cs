using System.Collections.Generic;

namespace MODS.Services
{
	public class ListComparison
	{
		public bool Compare (List<string> list1, List<string> list2)
		{
			//compare the elements of 2 lists to check if they are the same

			bool token = false;
			if (list1.Count != list2.Count)
			{
				token = true;   //if lists are not the same length (they should be as data set sizes are mostly consistent)
				return token;
			}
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
