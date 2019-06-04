using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Extensions;
using UtilitiesExtensionsLib.Utilities;
using MODS.Utils.SessionUtils;

namespace MODS.Pages.LoginLogout
{
	public class CustomLoginModel : PageModel
    {
		//bind client-side inputs to server-side variables (uses custom class, see below)
		[BindProperty]
		public LoginData LoginData { get; set; }

		//checks password entered by user against password stored in sql db
		public (bool userNameCheck, bool passwordCheck, string name, string email, int accessLevel, string accessLevelString) CheckPassword()
		{
			bool userNameCheck = false;	//keep two separate checks to make sure user gets the correct error message
			bool passwordCheck = false;

			using (var context = new TestEngContext())
			{
				//match username and (encrypted) password to db
				var user = context.Employees
					.Where(x => x.UserName == LoginData.UserName)
					.SingleOrDefault();
				if (user != null)
				{
					userNameCheck = true;
					var access = context.EmployeeAccessLevel.Where(x => x.AccessLevelId == user.AccessLevelId).SingleOrDefault();
					string passwordGivenSHA512 = HashCreator.CreateSHA2_512Hash(LoginData.Password);
					string passwordCorrectSHA512 = System.Text.RegularExpressions.Regex.Unescape(user.PasswordEncrypted);
					if (passwordGivenSHA512 == passwordCorrectSHA512)
					{
						passwordCheck = true;
					}
					return (userNameCheck, passwordCheck, user.FirstName + " " + user.LastName, user.InternalEmail, access.AccessLevelId, access.AccessLevel);
				}
				else
				{
					return (userNameCheck, passwordCheck, null, null, 0, null);
				}
			}
		}

		public void StoreCustomUserData(string userName, string name, string email, int accessLevel, string accessLevelString)
		{
			HttpContext.Session.SetString(LoginSessionNames.userName, userName);
			HttpContext.Session.SetString(LoginSessionNames.name, name);
			HttpContext.Session.SetString(LoginSessionNames.email, email);
			HttpContext.Session.SetInt32(LoginSessionNames.accessLevelInt, accessLevel);
			HttpContext.Session.SetString(LoginSessionNames.accessLevelString, accessLevelString);
			HttpContext.Session.SetBoolean(LoginSessionNames.loggedIn, true);
		}

		public IActionResult OnPost()
        {
			//modelstate indicates inputs have passed client-side validation
			if (ModelState.IsValid == true)
			{
				//check user inputs
				(bool userNameCheck, bool passwordCheck, string name, string email, int accessLevel, string accessLevelString) = CheckPassword();
				//if username is valid
				if (userNameCheck == true)
				{
					//and if password is correct
					if (passwordCheck == true)
					{
						//save user data in session storage
						StoreCustomUserData(LoginData.UserName, name, email, accessLevel, accessLevelString);
						bool token = Convert.ToBoolean(HttpContext.Session.GetBoolean(LoginSessionNames.loginRedirectToken));
						//redirect
						if (!token)
						{
							string url = "/Menus/" + accessLevelString + "_MainMenu";
							return new RedirectToPageResult(url);
						}
						else
						{
							string page = HttpContext.Session.GetString("page");
							return new RedirectToPageResult(page);
						}
					}
					else
					{
						ViewData["Error"] = "Incorrect Password";
						return Page();
					}
				}
				else
				{
					ViewData["Error"] = "Username Not Found";
					return Page();
				}
			}
			else
			{
				ViewData["Error"] = "Invalid Form Entry";
				return Page();
			}
        }
    }
	//custom class to bind form data and apply server-side validation
	public class LoginData
	{
		//square brackets [] enclose server-side validation attributes
		[Required(ErrorMessage = "Username Required!")]
		public string UserName { get; set; }

		[Required(ErrorMessage = "Password Required!")]
		public string Password { get; set; }
	}
}