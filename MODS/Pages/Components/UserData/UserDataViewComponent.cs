using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MODS.Tools;

namespace MODS.Pages.Components.UserData
{
	public class UserDataViewComponent : ViewComponent
	{
		public UserDataViewComponent() { }
		//run function when view component is invoked (in layout)
		public IViewComponentResult Invoke()
		{
			//get user data from session storage
			string username = HttpContext.Session.GetString("username");
			string name = HttpContext.Session.GetString("name");
			string accesslevel_string = HttpContext.Session.GetString("accesslevel_string");
			bool loggedin = Convert.ToBoolean(HttpContext.Session.GetBoolean("loggedin"));

			return View("UserDataDefault", (username, name, accesslevel_string, loggedin));	//return data to view ("view name", model type)
		}
	}
}