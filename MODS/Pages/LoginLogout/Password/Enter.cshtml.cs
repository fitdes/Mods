using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Utilities;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using UtilitiesExtensionsLib.Extensions;

namespace MODS.Pages.LoginLogout.Password
{
    public class EnterModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "UserName Required!")]
        public string resetUsername { get; set; }
        [BindProperty]
        public NewPassword newPassword { get; set; }



        //check hash code in web address (as sent to user in reset email) against hash stored in database
        public (bool, Employees) CheckHash(string hashGiven)
        {
            bool hashValid = false;

            using (var context = new TestEngContext())
            {
                var user = context.Employees.Where(x => x.UserName == resetUsername).SingleOrDefault();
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
                                ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Invalid!";
                                ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
                            }
                        }
                        else
                        {
                            ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Expired!";
                            ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
                        }
                    }
                    else
                    {
                        ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Not Found!";
                        ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
                    }
                }
                else
                {
                    ViewData["Error"] = "Password Reset Unsuccessful - Username Not Found!";
                }
                return (hashValid, user);
            }
        }
        public void UpdatePassword()
        {
            //if new passwords entered match
            if (newPassword.NewPassword1 == newPassword.NewPassword2)
            {
                using (var context = new TestEngContext())
                {
                    var user = context.Employees.Where(x => x.UserName == resetUsername).SingleOrDefault();
                    if (user != null)
                    {
                        user.PasswordEncrypted = HashCreator.CreateSHA2_512Hash(newPassword.NewPassword1);
                        context.SaveChanges();
                    }
                }
            }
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
        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                //check hash against db
                var (hashValid, user) = CheckHash(RouteData.Values["id"].ToString());
                //if hash is valid
                if (hashValid)
                {
                    //update password
                    UpdatePassword();
                    //save user data
                    string accessLevel = StoreLoginData(user);
                    //redirect to main menu --> normal login behaviour
                    return new RedirectToPageResult("/Home");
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
    public class NewPassword
    {
        static string passwordError = "Passwords must contain (at least) 1 uppercase letter, 1 lowercase letter," +
                "1 number and 1 special character, and be at least 8 characters long";

        //example of multiple client-side validation requirements
        [Required(ErrorMessage = "New Password Required!")]
        [MinLength(8, ErrorMessage = "Password Invalid: Must be longer than 8 characters!")]
        [MaxLength(30, ErrorMessage = "Password Invalid: Must be shorter than 30 characters!")]
        [RegularExpression(@"^.*(?=.*[A-Z])(?=.*[a-z])(?=.*[\d])(?=.*[\W]).*$", ErrorMessage = "Password Invalid: Passwords must contain (at least) 1 uppercase letter, 1 lowercase letter, 1 number and 1 special character, and be at least 8 characters long")] //ensure password includes lowercase, uppercase, number and special character using regex
        public string NewPassword1 { get; set; }
        [Required(ErrorMessage = "Password Confirmation Required!")]
        [Compare(nameof(NewPassword1), ErrorMessage = "Passwords Must Match!")] //compare two fields and ensure they are the same
        public string NewPassword2 { get; set; }
    }
}