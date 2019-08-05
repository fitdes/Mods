using System;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Utils.SessionUtils
{
	//class to check user access level against permitted access levels listed in the pagemodel of each page using redirect system
	public static class Redirect
	{ 
		public static (bool, bool) LoginAccessRedirect(int[] permittedlevels)
		{
			HttpContextAccessor Access = new HttpContextAccessor();

			//check user is logged in
			bool loginCheck = Convert.ToBoolean(Access.HttpContext.Session.GetBoolean(LoginSessionNames.loggedIn));

			//check user access level
			bool accessLevelCheck = false;
			//no need to check if user isn't logged in --> login status takes precedence
			if (loginCheck)
			{
				int userAccessLevel = Convert.ToInt32(Access.HttpContext.Session.GetInt32(LoginSessionNames.accessLevelInt));
				foreach (int i in permittedlevels)
				{
					//check user access level against permitted access levels and set flag accordingly
					if (userAccessLevel == i)
					{
						accessLevelCheck = true;
					}
				}
			}
			
			//return
			return (loginCheck, accessLevelCheck);
		}
	}
}