//determine which .net (specifically ASP.NET core --> framework site is built on) libraries to include
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MODS.Utils.TestEngDb;
using System.Linq;
using UtilitiesExtensionsLib.Extensions;
using MODS.Utils.SessionUtils;
using System.ComponentModel.DataAnnotations;
using UtilitiesExtensionsLib.Utilities;
using System.Collections.Generic;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using System;

namespace MODS.Pages
{
	//define class as pagemodel type (automatic)
	public class IndexModel : PageModel
	{
		//"bind" form values to server side --> gets data entered into form when the page is submitted
		[BindProperty]
		[Required]
		public string username { get; set; }
		[BindProperty]
		[Required]
		public string password { get; set; }

		//function to check user exists based on username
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
		//function to check password
		public bool CheckPassword(Employees user)
		{
			bool check = false;
			if (HashCreator.CreateSHA2_512Hash(password).SequenceEqual(user.PasswordEncrypted))
				check = true;
			return check;
		}
		public bool CheckFirstTimeLogin(Employees user)
		{
			bool check = false;
			if (user.EmployeePasswordResets.Count == 0 || user.PasswordEncrypted.SequenceEqual(HashCreator.CreateSHA2_512Hash("password")))
				check = true;	//set true if user is logging in for the first time/with default password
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
		//function to get and store user data in server-side session storage
		public void StoreLoginData(Employees user)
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
			}
		}
		//handles login button press
		public IActionResult OnPostSubmit()
		{
			if (ModelState.IsValid)
			{
				//check user exists
				Employees user = CheckUser();
				//first time login --> check if pw reset table entry corresponds to employee id and redirect to new pw entry page
				if (user != null)
				{
					//check password is correct
					if (CheckPassword(user))
					{
						//first time login --> if user is logging in for the first time (with default password), make them create a new password
						if (CheckFirstTimeLogin(user))
						{
							//redirect to password reset page with newly generated 64-bit hash
							string hash = FirstTimeLoginResetPassword(user);
							return new RedirectResult("./LoginLogout/Password/Enter/" + hash);
						}
						else
						{
							//store user data and redirect to main menu
							StoreLoginData(user);
							return new RedirectToPageResult("/Home");
						}
					}
					else
					{
						//if password is wrong
						ViewData["LoginError"] = "Incorrect Password!";
						return Page();
					}
				}
				else
				{
					//if username doesn't exist --> return page with error message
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
		public List<ServiceMessage> GetServiceMessages()
		{
			List<ServiceMessage> messages = new List<ServiceMessage>();
			try
			{
				//put inside try catch to avoid sql database issues
				using (var context = new TestEngContext())
				{
					//take (up to) 10 most recent messages
					 messages = context.ServiceMessage
						.Include(x => x.Employee)
						.OrderByDescending(x => x.ServiceMessageUpdated)
						.Take(10).ToList();
				}
			}
			catch (Microsoft.Data.SqlClient.SqlException e)
			{
				ServiceMessage errorMessage = new ServiceMessage
				{
					ServiceMessageTitle = "##### SQL Database Error #####",
					ServiceMessage1 = e.ErrorCode + ": " + e.Message + "<br />" + "<br />" + 
						"<span style=\"color: red\">" +
						"Please contact support:" + "<br />" + 
						"Tom Dwyer" + "<br />" + "tom.dwyer@gb.mahle.com" +
						"</span>",
					Employee = new Employees
					{
						FirstName = "#####",
						LastName = "#####"
					},
					ServiceMessageUpdated = DateTime.Now
				};
				//fill messages with error
				for (int i = 0; i < 10; i++)
				{
					messages.Add(errorMessage);
				}
			}
			return messages;
		}
	}
}