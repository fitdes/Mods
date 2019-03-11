using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using MODS.Tools;
using System.Collections.Generic;
using MODS.Services;

namespace MODS.Pages.LoginLogout.Password
{
    public class NewPasswordEntryModel : PageModel
    {
		[BindProperty]
		[Required(ErrorMessage = "Required")]
		public string UserName { get; set; }
		[BindProperty]
		public PasswordChange NewPassword { get; set; }

		//check hash code in web address (as sent to user in reset email) against hash stored in database
		public bool CheckHash(string hashGiven)
		{
			List<SqlColumn> columns = new List<SqlColumn>
			{
				new SqlColumn { Name = "hash" },
				new SqlColumn { Name = "expiry" }
			};
			List<SqlTable> tables = new List<SqlTable>
			{
				new SqlTable { Name = "employeePasswordResets", Alias = "a", InnerJoins = new List<SqlInnerJoin>
				{
					new SqlInnerJoin { Table = "employees", AliasA = "a", AliasB = "b", ColumnA = "employeeId" }
				}}
			};
			List<SqlFilter> filters = new List<SqlFilter>
			{
				new SqlFilter { Type = "userName", Value = UserName }
			};
			List<SqlSort> sorts = new List<SqlSort>
			{
				new SqlSort { Type = "resetId", Order = "DESC" }
			};
			SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns, "TOP 1") + sql.From(tables) + sql.Where(filters) + sql.Order(sorts) + SqlQueries.End;
			using (SqlConnection newPasswordHashCheckCon = new SqlConnection())
			{
				sql.Connect(newPasswordHashCheckCon);
				List<string> data = sql.ExecuteList(newPasswordHashCheckCon, query, columns, filters);
				string hashCorrect = data[0];
				DateTime expiry = Convert.ToDateTime(data[1]);

				bool hashValid = false;
				if (expiry.Year == 0001)	//if query returns no data, set expiry date as current time (ensures error message is correct)
				{
					expiry = DateTime.Now;
				}
				//check if hash is still valid (generated <24 hours ago)
				if ((DateTime.Now - expiry).TotalDays < 1)
				{
					//check hash string is not empty
					if (!string.IsNullOrEmpty(hashCorrect))
					{
						//check hash in page address matches that stored in db
						if (hashGiven == hashCorrect)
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
						ViewData["Error"] = "Password Reset Unsuccessful - Username Not Found";
					}
				}
				else
				{
					ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Expired";
					ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
				}
				return hashValid;
			}
		}
		public void UpdatePassword()
		{
			//if new passwords entered match
			if (NewPassword.NewPassword1 == NewPassword.NewPassword2)
			{
				HashCreator hc = new HashCreator();
				string newPasswordEncrypted = hc.CreateSHA2_512Hash(NewPassword.NewPassword1);
				List<SqlColumn> columns = new List<SqlColumn>
				{
					new SqlColumn { Name = "passwordEncrypted", Parameterized = true, Value = newPasswordEncrypted }
				};
				List<SqlFilter> filters = new List<SqlFilter>
				{
					new SqlFilter { Type = "userName", Value = UserName }
				};
				SqlQueries sql = new SqlQueries();
				string query = sql.Update(columns, "employees") + sql.Where(filters) + SqlQueries.End;
				using (SqlConnection newPasswordSetCon = new SqlConnection())
				{
					sql.Connect(newPasswordSetCon);
					sql.ExecuteVoid(newPasswordSetCon, query, columns, filters);
				}
			}
		}
        public IActionResult OnPost()
        {
			if (ModelState.IsValid)
			{
				//get hash string from page address
				string hashGiven = RouteData.Values["id"].ToString();
				//check hash against db
				bool hashValid = CheckHash(hashGiven);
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
		[Required(ErrorMessage = "Required")]
		[MinLength(8, ErrorMessage = "Password Invalid: Must be longer than 8 characters!")]
		[MaxLength(30, ErrorMessage = "Password Invalid: Must be shorter than 30 characters!")]
		[RegularExpression(@"^.*(?=.*[A-Z])(?=.*[a-z])(?=.*[\d])(?=.*[\W]).*$", ErrorMessage = "Password Invalid: " +
			"Must contain specified characters")] //ensure password includes lowercase, uppercase, number and special character using regex
		public string NewPassword1 { get; set; } 

		[Required(ErrorMessage = "Required")]
		[Compare(nameof(NewPassword1), ErrorMessage = "Passwords Must Match!")] //compare two fields and ensure they are the same
		public string NewPassword2 { get; set; }
	}
}