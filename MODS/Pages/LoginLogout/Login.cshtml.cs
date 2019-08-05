using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;
using MODS.Utils.SessionUtils;
using System;
using Microsoft.EntityFrameworkCore;

namespace MODS.Pages.LoginLogout
{
	public class LoginModel : PageModel
    {
		//bind client-side inputs to server-side variables (uses custom class, see below)
		[BindProperty]
		[Required(ErrorMessage = "Username Required!")]
		public string username { get; set; }
		[BindProperty]
		[Required(ErrorMessage = "Password Required!")]
		public string password { get; set; }

		//check user exists
		public Employees CheckUser()
		{
			Employees user = null;
			using (var context = new TestEngContext())
			{
				user = context.Employees
					.Where(x => x.UserName == username)
					.Include(x => x.EmployeePasswordResets)
					.SingleOrDefault();
			}
			return user;
		}
		//check password
		public bool CheckPassword(Employees user)
		{
			bool check = false;
			if (HashCreator.CreateSHA2_512Hash(password).SequenceEqual(user.PasswordEncrypted))
			{
				check = true;
			}
			return check;
		}
		public bool CheckFirstTimeLogin(Employees user)
		{
			bool check = false;
			if (user.EmployeePasswordResets.Count == 0 || user.PasswordEncrypted.SequenceEqual(HashCreator.CreateSHA2_512Hash("password")))
				check = true;   //set true if user is logging in for the first time/with default password
			return check;
		}
		public string FirstTimeLoginResetPassword(Employees user)
		{
			string hash = HashCreator.CreateRNGHash(64);
			var reset = new EmployeePasswordResets
			{
				EmployeeId = user.EmployeeId,
				Hash = hash
			};
			using (var context = new TestEngContext())
			{
				context.EmployeePasswordResets.Add(reset);
				context.SaveChanges();
			}
			HttpContext.Session.SetBoolean(LoginSessionNames.firstTimePasswordReset, true);
			HttpContext.Session.SetString(LoginSessionNames.firstTimeUserName, user.UserName);
			return hash;
		}
		//get and store user data
		public string StoreLoginData(Employees user)
		{
			HttpContext.Session.SetString(LoginSessionNames.userName, user.UserName);
			HttpContext.Session.SetString(LoginSessionNames.name, user.FirstName + " " + user.LastName);
			HttpContext.Session.SetString(LoginSessionNames.email, user.InternalEmail);
			HttpContext.Session.SetBoolean(LoginSessionNames.loggedIn, true);
			using (var context = new TestEngContext())
			{
				var access = context.EmployeeAccessLevel.Where(x => x.AccessLevelId == user.AccessLevelId).SingleOrDefault();
				HttpContext.Session.SetInt32(LoginSessionNames.accessLevelInt, access.AccessLevelId);
				HttpContext.Session.SetString(LoginSessionNames.accessLevelString, access.AccessLevel);
				return access.AccessLevel;
			}
		}
		public IActionResult OnPostSubmit()
        {
			//modelstate indicates inputs have passed client-side validation
			if (ModelState.IsValid == true)
			{
				//check user exists
				Employees user = CheckUser();
				if (user != null)
				{
					//check password
					if (CheckPassword(user))
					{
						//check is user is logging in for the first time with default password
						if (CheckFirstTimeLogin(user))
						{
							string hash = FirstTimeLoginResetPassword(user);
							return new RedirectResult("./Password/Enter/" + hash);
						}
						else
						{
							//store user data and redirect
							string accessLevel = StoreLoginData(user);
							if (Convert.ToBoolean(HttpContext.Session.GetBoolean(LoginSessionNames.loginRedirectToken)))
							{
								//if user has been redirected to login page --> redirect them back where they came from
								//remove token first
								HttpContext.Session.Remove(LoginSessionNames.loginRedirectToken);
								return new RedirectToPageResult(HttpContext.Session.GetString("page"));
							}
							else
							{
								//else redirect them to main menu (normal login behaviour)
								return new RedirectToPageResult("/Menus/" + accessLevel + "_MainMenu");
							}
						}
					}
					else
					{
						ViewData["LoginError"] = "Incorrect Password!";
						return Page();
					}
				}
				else
				{
					ViewData["LoginError"] = "Username Not Found!";
					return Page();
				}
			}
			else
			{
				ViewData["LoginError"] = "Username and Password Required!";
				return Page();
			}
        }
    }
}