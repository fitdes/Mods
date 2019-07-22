using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.LoginLogout
{
	public class NewUserModel : PageModel
    {
		[BindProperty]
		public Employees newUser { get; set; }
		[BindProperty]
		public string email { get; set; }
		[BindProperty]
		public string accessLevel { get; set; }

		public string DropDownHTML(string target, int componentNo = 0)
		{
			return FormInputs.DropDowns(target, i: componentNo);
		}
		public IActionResult OnPost()
        {
			if (ModelState.IsValid)
			{
				using (var context = new TestEngContext())
				{
					if (email.Contains("@"))
					{
						newUser.InternalEmail = email;
					}
					else
					{
						newUser.InternalEmail = email + "@gb.mahle.com";
					}
					newUser.AccessLevelId = context.EmployeeAccessLevel.Where(x => x.AccessLevel == accessLevel).Select(x => x.AccessLevelId).Single();
					newUser.PasswordEncrypted = HashCreator.CreateSHA2_512Hash("password");
					context.Employees.Add(newUser);
					context.SaveChanges();
				}
				//add values to session storage for "FormSubmit" success message
				HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New User Form");
				HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Username/Name:");
				HttpContext.Session.SetString(FormSubmitSessionNames.value1, newUser.UserName + "/" + newUser.LastName + ", " + newUser.FirstName);
				//redirect
				return new RedirectResult("/Services/FormSubmit");
			}
			else
			{
				return Page();
			}
        }
    }
}