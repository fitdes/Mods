using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using MODS.Tools;

namespace MODS.Pages.LoginLogout
{
	public class CustomLoginModel : PageModel
    {
		//bind client-side inputs to server-side variables (uses custom class, see below)
		[BindProperty]
		public LoginDataClass LoginData { get; set; }

		//checks password entered by user against password stored in sql db
		public (bool uncheck, bool pwcheck, string name, string email, int accesslevel, string accesslevel_string) CheckPassword(LoginDataClass data)
		{
			string username = data.Username;
			HashCreator hc = new HashCreator();
			string password_given = hc.CreateSHA2_512Hash(data.Password);	//passwords stored with SHA2-512 encryption in db (not plaintext)

			using (SqlConnection customlogin_con = new SqlConnection())
			{
				customlogin_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				//search for user info in sql db using entered username
				SqlCommand customlogin_cmd = new SqlCommand("SELECT lastName, firstName, internalEmail, a.accessLevelId, accessLevel, " +
					"passwordEncrypted " + 
					"FROM employees AS a " +
					"INNER JOIN dbo.employeeAccessLevel AS b ON a.accessLevelId = b.accessLevelId " +
					"WHERE userName = @userName", customlogin_con);

				customlogin_cmd.Parameters.AddWithValue("@userName", username);

				customlogin_con.Open();

				SqlDataReader customlogin_rdr = customlogin_cmd.ExecuteReader();
				string name = null;
				string email = null;
				int accesslevel = 0;
				string accesslevel_string = null;
				string password_correct = null;

				while (customlogin_rdr.Read())
				{
					name = customlogin_rdr.GetValue(1).ToString() + " " + customlogin_rdr.GetValue(0).ToString();
					email = customlogin_rdr.GetValue(2).ToString();
					accesslevel = Convert.ToInt32(customlogin_rdr.GetValue(3));
					accesslevel_string = customlogin_rdr.GetValue(4).ToString();
					password_correct = customlogin_rdr.GetValue(5).ToString();	//encrypted
				}
				customlogin_rdr.Close();
				customlogin_con.Close();

				//if no name (and therefore no data at all) is returned by query, username is invalid, flag
				bool uncheck = false;
				if (!string.IsNullOrEmpty(name))
				{
					uncheck = true;
				}

				//check if password entered matches password stored, flag
				bool pwcheck = false;
				password_correct = System.Text.RegularExpressions.Regex.Unescape(password_correct);	//prevent escape characters in strings (messes up comparison)
				if (password_given == password_correct)	//compare encrypted strings --> encryption same every time using SHA2-512 algorithm
				{
					pwcheck = true;
				}
				return (uncheck, pwcheck, name, email, accesslevel, accesslevel_string);
			}
		}

		public void StoreCustomUserData(string username, string name, string email, int accesslevel, string accesslevel_string)
		{
			HttpContext.Session.SetString("username", username);
			HttpContext.Session.SetString("name", name);
			HttpContext.Session.SetString("email", email);
			HttpContext.Session.SetInt32("accesslevel", accesslevel);
			HttpContext.Session.SetString("accesslevel_string", accesslevel_string);
			HttpContext.Session.SetBoolean("loggedin", true);
		}

		public IActionResult OnPost()
        {
			//modelstate indicates inputs have passed client-side validation
			if (ModelState.IsValid == true)
			{
				//check user inputs
				(bool uncheck, bool pwcheck, string name, string email, int accesslevel, string accesslevel_string) = CheckPassword(LoginData);
				//if username is valid
				if (uncheck == true)
				{
					//and if password is correct
					if (pwcheck == true)
					{
						//save user data in session storage
						StoreCustomUserData(LoginData.Username, name, email, accesslevel, accesslevel_string);
						bool token = Convert.ToBoolean(HttpContext.Session.GetBoolean("loginredirecttoken"));
						//redirect
						if (!token == true)
						{
							string url = "/Menus/" + accesslevel_string + "_MainMenu";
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
	public class LoginDataClass
	{
		//square brackets [] enclose server-side validation attributes
		[Required(ErrorMessage = "Username Required!")]
		public string Username { get; set; }

		[Required(ErrorMessage = "Password Required!")]
		public string Password { get; set; }
	}
}