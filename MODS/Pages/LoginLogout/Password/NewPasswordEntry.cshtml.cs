using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using MODS.Tools;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.LoginLogout.Password
{
	public class NewPasswordEntryModel : PageModel
    {
		[BindProperty]
		[Required(ErrorMessage = "UserName Required!")]
		public string UserName { get; set; }
		[BindProperty]
		public PasswordChange NewPassword { get; set; }

		//check hash code in web address (as sent to user in reset email) against hash stored in database
		public bool CheckHash(string hashGiven)
		{
			bool hashValid = false;

			using (var context = new TestEngContext())
			{
				var user = context.Employees.Where(x => x.UserName == UserName).SingleOrDefault();
				if (user != null)
				{
					int userId = user.EmployeeId;
					var reset = context.EmployeePasswordResets
					.Where(x => x.EmployeeId == userId)
					.OrderByDescending(x => x.Expiry)
					.FirstOrDefault();

					if (reset != null)
					{
						if ((DateTime.Now - reset.Expiry).TotalDays < 1)
						{
							if (reset.Hash == hashGiven)
							{
								hashValid = true;
							}
							else
							{
								ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Invalid";
								ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
							}
						}
						else
						{
							ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Expired";
							ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
						}
					}
					else
					{
						ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Not Found";
						ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
					}
				}
				else
				{
					ViewData["Error"] = "Password Reset Unsuccessful - Username Not Found";
				}
				return hashValid;
			}
		}
		public void UpdatePassword()
		{
			//if new passwords entered match
			if (NewPassword.NewPassword1 == NewPassword.NewPassword2)
			{
				using (var context = new TestEngContext())
				{
					var user = context.Employees.Where(x => x.UserName == UserName).SingleOrDefault();
					if (user != null)
					{
						user.PasswordEncrypted = HashCreator.CreateSHA2_512Hash(NewPassword.NewPassword1);
						context.SaveChanges();
					}
				}
			}
		}
        public IActionResult OnPost()
        {
			if (ModelState.IsValid)
			{
				//check hash against db
				bool hashValid = CheckHash(RouteData.Values["id"].ToString());
				//if hash is valid
				if (hashValid ==  true)
				{
					//display success message with link to login page
					UpdatePassword();
					return new RedirectToPageResult("/LoginLogout/CustomLogin");
				}
				else
				{
					return Page();
				}
			}
			else
			{
				return Page();
			}
		}
    }
	public class PasswordChange
	{
		//example of multiple client-side validation requirements
		[Required(ErrorMessage = "New Password Required!")]
		[MinLength(8, ErrorMessage = "Password Invalid: Must be longer than 8 characters!")]
		[MaxLength(30, ErrorMessage = "Password Invalid: Must be shorter than 30 characters!")]
		[RegularExpression(@"^.*(?=.*[A-Z])(?=.*[a-z])(?=.*[\d])(?=.*[\W]).*$", ErrorMessage = "Password Invalid: " +
			"Must contain specified characters")] //ensure password includes lowercase, uppercase, number and special character using regex
		public string NewPassword1 { get; set; } 
		[Required(ErrorMessage = "Password Confirmation Required!")]
		[Compare(nameof(NewPassword1), ErrorMessage = "Passwords Must Match!")] //compare two fields and ensure they are the same
		public string NewPassword2 { get; set; }
	}
}