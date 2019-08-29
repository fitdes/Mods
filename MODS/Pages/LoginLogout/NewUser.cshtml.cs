using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MODS.Utils.LoginLogoutUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;
using System;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.LoginLogout
{
    public class NewUserModel : PageModel
    {
        [BindProperty]
        public NewUser_User user { get; set; }  //bind class --> NOT db entity --> contains model binding specifically for this form without messing up the entity

        public Employees AssignUserInfo(TestEngContext c)
        {
            Employees userEntity = new Employees
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.Username,
                Title = user.Title,
                InternalEmail = user.Email,
                InternalNumber = Convert.ToInt32(user.Phone),   //phone number is string (to avoid "required" submission error --> convert
                PasswordEncrypted = HashCreator.CreateSHA2_512Hash("password")
            };
            //access level from db
            userEntity.AccessLevelId = c.EmployeeAccessLevel.Where(x => x.AccessLevel == user.AccessLevel).Select(x => x.AccessLevelId).Single();
            return userEntity;
        }
        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                using (var context = new TestEngContext())
                {
                    Employees userEntity = AssignUserInfo(context);
                    // Check existence of employee by email
                    if (!context.Employees
                        .Any(x => x.InternalEmail == userEntity.InternalEmail))
                    {
                        context.Employees.Add(userEntity);
                        context.SaveChanges();
                        //add values to session storage for "FormSubmit" success message
                        HttpContext.Session.SetString(FormSubmitSessionNames.formType, "New User Form");
                        HttpContext.Session.SetString(FormSubmitSessionNames.heading1, "Username/Name:");
                        HttpContext.Session.SetString(FormSubmitSessionNames.value1, user.Username + "/" + user.LastName + ", " + user.FirstName);
                        //redirect
                        return new RedirectResult("/Services/FormSubmit");
                    }
                    else
                    {
                        HttpContext.Session.SetString(GlobalSessionNames.redirectMessage, "Email account already exists - please ask user to reset password on login screen.");
                        return new RedirectResult("/LoginLogout/NewUser");
                    }
                }
            }
            else
            {
                return Page();
            }
        }
    }
}