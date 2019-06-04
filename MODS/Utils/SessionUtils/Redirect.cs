using System;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Utils.SessionUtils
{
	//class to check user access level against permitted access levels listed in the pagemodel of each page using redirect system
	public class Redirect
	{ 
		public int LoginAccessRedirect(int[] permittedlevels)
		{
			int redirecttoken = 0;

			HttpContextAccessor Access = new HttpContextAccessor();

			//get user login and access level from session storage (stored when user logs in)
			bool loggedin = Convert.ToBoolean(Access.HttpContext.Session.GetBoolean(LoginSessionNames.loggedIn));
			int accesslevel = Convert.ToInt32(Access.HttpContext.Session.GetInt32(LoginSessionNames.accessLevelInt));

			//first check if user is logged in
			if (!loggedin == true) //if they aren't
			{
				redirecttoken = 1;
			}
			else
			{
				bool accessmatch = false;
				foreach (int i in permittedlevels) { //check user access level against permitted access levels and set flag accordingly
					if (accesslevel == i)
					{
						accessmatch = true;
					}
				}
				if (accessmatch == false)
				{
					redirecttoken = 1;
				}
			}
			return redirecttoken;
		}
	}
}