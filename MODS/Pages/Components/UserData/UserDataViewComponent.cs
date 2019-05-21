using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MODS.Tools;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Pages.Components.UserData
{
	public class UserDataViewComponent : ViewComponent
	{
		public UserDataViewComponent() { }
		//run function when view component is invoked (in layout)
		public IViewComponentResult Invoke()
		{
			//get user data from session storage
			string userName = HttpContext.Session.GetString("loginData_userName");
			string name = HttpContext.Session.GetString("loginData_name");
			string accessLevelString = HttpContext.Session.GetString("loginData_accessLevelString");
			bool loggedIn = Convert.ToBoolean(HttpContext.Session.GetBoolean("loginData_loggedIn"));

			return View("UserDataDefault", (userName, name, accessLevelString, loggedIn));	//return data to view ("view name", model type)
		}
	}
}