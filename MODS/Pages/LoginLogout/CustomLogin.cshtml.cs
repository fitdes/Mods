using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using MODS.Tools;
using System.Collections.Generic;
using MODS.Services;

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
			List<SqlColumn> columns = new List<SqlColumn>
			{
				new SqlColumn { Name = "(firstName + ' ' + lastName)" },
				new SqlColumn { Name = "internalEmail" },
				new SqlColumn { Name = "accessLevelId", Join = "a" },
				new SqlColumn { Name = "accessLevel" },
				new SqlColumn { Name = "passwordEncrypted" }
			};
			List<SqlTable> tables = new List<SqlTable>
			{
				new SqlTable { Name = "employees", Alias = "a", InnerJoins = new List<SqlInnerJoin>
				{
					new SqlInnerJoin { Table = "employeeAccessLevel", AliasA = "a", AliasB = "b", ColumnA = "accessLevelId" }
				}}
			};
			string userName = LoginData.UserName;
			List<SqlFilter> filters = new List<SqlFilter>
			{
				new SqlFilter { Type = "userName", Value = userName }
			};
			SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns) + sql.From(tables) + sql.Where(filters) + SqlQueries.End;

			using (SqlConnection customLoginCon = new SqlConnection())
			{
				sql.Connect(customLoginCon);
				List<string> sqlData = sql.ExecuteList(customLoginCon, query, columns, filters);
				string name = sqlData[0];
				string email = sqlData[1];
				int accessLevel = Convert.ToInt32(sqlData[2]);
				string accessLevelString = sqlData[3];
				string passwordCorrectSHA512 = sqlData[4];

				//if no name (and therefore no data at all) is returned by query, username is invalid, flag
				bool userNameCheck = false;
				if (!string.IsNullOrEmpty(name))
				{
					userNameCheck = true;
				}

				//check if password entered matches password stored, flag
				bool passwordCheck = false;
				HashCreator hc = new HashCreator();
				string passwordGivenSHA512 = hc.CreateSHA2_512Hash(LoginData.Password);   //passwords stored with SHA2-512 encryption in db (not plaintext)
				passwordCorrectSHA512 = System.Text.RegularExpressions.Regex.Unescape(passwordCorrectSHA512);	//prevent escape characters in strings (messes up comparison)
				if (passwordGivenSHA512 == passwordCorrectSHA512)	//compare encrypted strings --> encryption same every time using SHA2-512 algorithm
				{
					passwordCheck = true;
				}
				return (userNameCheck, passwordCheck, name, email, accessLevel, accessLevelString);
			}
		}

		public void StoreCustomUserData(string userName, string name, string email, int accessLevel, string accessLevelString)
		{
			HttpContext.Session.SetString("loginData_username", userName);
			HttpContext.Session.SetString("loginData_name", name);
			HttpContext.Session.SetString("loginData_email", email);
			HttpContext.Session.SetInt32("loginData_accesslevel", accessLevel);
			HttpContext.Session.SetString("loginData_accesslevel_string", accessLevelString);
			HttpContext.Session.SetBoolean("loginData_loggedin", true);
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
						bool token = Convert.ToBoolean(HttpContext.Session.GetBoolean("loginRedirectToken"));
						//redirect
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