//determine which .net (specifically ASP.NET core --> framework site is built on) libraries to include
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Extensions;
using MODS.Utils.SessionUtils;

namespace MODS.Pages
{
    //define class as pagemodel type (automatic)
    public class IndexModel : PageModel
    {
        //login function to get user info from sql db based on windows username (same as mods username)
        public (string userName, string name, string email, int accessLevel, string accesslevelString) Login()
        {
            using (var context = new TestEngContext())
            {
                var user = context.Employees.Where(x => x.UserName == Environment.UserName).SingleOrDefault();
                var access = context.EmployeeAccessLevel.Where(x => x.AccessLevelId == user.AccessLevelId).SingleOrDefault();
                return (user.UserName, user.FirstName + " " + user.LastName, user.InternalEmail, access.AccessLevelId, access.AccessLevel);
            }
        }
        //function to store user data in server-side session storage (called upon login) --> not included as part of sql execution function ...
        //because only want to store data on login, not initial data load
        public void StoreUserData(string userName, string name, string email, int accessLevel, string accessLevelString)
        {
            HttpContext.Session.SetString(LoginSessionNames.userName, userName);
            HttpContext.Session.SetString(LoginSessionNames.name, name);
            HttpContext.Session.SetString(LoginSessionNames.email, email);
            HttpContext.Session.SetInt32(LoginSessionNames.accessLevelInt, accessLevel);
            HttpContext.Session.SetString(LoginSessionNames.accessLevelString, accessLevelString);
            HttpContext.Session.SetBoolean(LoginSessionNames.loggedIn, true);
        }

        //determines what happens when "login" button is pressed
        public IActionResult OnPostSubmit()
        {
            if (ModelState.IsValid)
            {
                //get login data
                //(string userName, string name, string email, int accessLevel, string accessLevelString) = Login();
                string userName = "M0064900";
                string name = "Tom Dwyer";
                string email = "tom.dwyer@gb.mahle.com";
                int accessLevel = 5;
                string accessLevelString = "Admin";
                //store user data in session storage
                StoreUserData(userName, name, email, accessLevel, accessLevelString);
                //if user has been redirected to login page, redirect them back where they came from after logging in (if token = true)
                //else redirect to main menu based on access level
                bool token = Convert.ToBoolean(HttpContext.Session.GetBoolean(LoginSessionNames.loginRedirectToken));
                if (!token == true)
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
                return Page();
            }
        }
        //determine what happens when "login as different user" button is pressed
        public IActionResult OnPostDifferentUser()
        {
            if (ModelState.IsValid)
            {
                return new RedirectToPageResult("/LoginLogout/CustomLogin");
            }
            else
            {
                return Page();
            }
        }
    }
}