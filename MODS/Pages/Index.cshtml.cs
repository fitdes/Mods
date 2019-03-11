//determine which .net (specifically ASP.NET core --> framework site is built on) libraries to include
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using MODS.Tools;
using System.Collections.Generic;
using MODS.Services;

namespace MODS.Pages
{
	//define class as pagemodel type (automatic)
	public class IndexModel : PageModel
	{
		//login function to get user info from sql db based on windows username (same as mods username)
		public (string userName, string name, string email, int accessLevel, string accesslevelString) Login()
		{
			List<SqlColumn> columns = new List<SqlColumn>
			{
				new SqlColumn { Name = "(firstName + ' ' + lastName)" },
				new SqlColumn { Name = "internalEmail" },
				new SqlColumn { Name = "accessLevelId", Join = "a" },
				new SqlColumn { Name = "accessLevel" }
			};
			List<SqlTable> tables = new List<SqlTable>
			{
				new SqlTable { Name = "employees", Alias = "a", InnerJoins = new List<SqlInnerJoin>
				{
					new SqlInnerJoin { Table = "employeeAccessLevel", AliasA = "a", AliasB = "b", ColumnA = "accessLevelId" }
				}}
			};
			string userName = Environment.UserName; //windows username
			List<SqlFilter> filters = new List<SqlFilter>
			{
				new SqlFilter { Type = "userName", Value = userName }	
			};
			SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns) + sql.From(tables) + sql.Where(filters) + SqlQueries.End;

			using (SqlConnection loginCon = new SqlConnection())
			{
				sql.Connect(loginCon);
				List<string> loginData = sql.ExecuteList(loginCon, query, columns, filters);
				return (userName, loginData[0], loginData[1], Convert.ToInt32(loginData[2]), loginData[3]);
			}
		}
		//function to store user data in server-side session storage (called upon login) --> not included as part of sql execution function ...
		//because only want to store data on login, not initial data load
		public void StoreUserData(string userName, string name, string email, int accessLevel, string accessLevelString)
		{
			HttpContext.Session.SetString("loginData_userName", userName);
			HttpContext.Session.SetString("loginData_name", name);
			HttpContext.Session.SetString("loginData_email", email);
			HttpContext.Session.SetInt32("loginData_accessLevel", accessLevel);
			HttpContext.Session.SetString("loginData_accessLevelString", accessLevelString);
			HttpContext.Session.SetBoolean("loginData_loggedIn", true);
		}
		//determines what happens when "login" button is pressed
		public IActionResult OnPostSubmit()
		{
			if (ModelState.IsValid)
			{
				//get login data
				(string userName, string name, string email, int accessLevel, string accessLevelString) = Login();
				//store user data in session storage
				StoreUserData(userName, name, email, accessLevel, accessLevelString);
				//if user has been redirected to login page, redirect them back where they came from after logging in (if token = true)
				//else redirect to main menu based on access level
				bool token = Convert.ToBoolean(HttpContext.Session.GetBoolean("loginRedirectToken"));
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