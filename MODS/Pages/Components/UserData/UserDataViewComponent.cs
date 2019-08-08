using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using UtilitiesExtensionsLib.Extensions;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.Components.UserData
{
	public class UserDataViewComponent : ViewComponent
	{
		public UserDataViewComponent() { }
		//run function when view component is invoked (in layout)
		public IViewComponentResult Invoke()
		{
			//get user data from session storage
			string userName = HttpContext.Session.GetString(LoginSessionNames.userName);
			string name = HttpContext.Session.GetString(LoginSessionNames.name);
			string accessLevelString = HttpContext.Session.GetString(LoginSessionNames.accessLevelString);
			if (accessLevelString == "TestEngineer")
				accessLevelString = "Test Engineer";
			bool loggedIn = Convert.ToBoolean(HttpContext.Session.GetBoolean(LoginSessionNames.loggedIn));

			return View("UserDataDefault", (userName, name, accessLevelString, loggedIn));	//return data to view ("view name", model type)
		}
	}
}