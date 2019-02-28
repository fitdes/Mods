//determine which .net (specifically ASP.NET core --> framework site is built on) libraries to include
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using MODS.Tools;

namespace MODS.Pages
{
	//define class as pagemodel type (automatic)
	public class IndexModel : PageModel
	{
		//login function to get user info from sql db based on windows username (same as mods username)
		public (string username, string name, string email, int accesslevel, string accesslevel_string) Login()
		{
			//get windows username
			string username = Environment.UserName;

			using (SqlConnection login_con = new SqlConnection())
			{
				//instantiate sql server connection
				login_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				//define sql command (get info where username = ...)
				SqlCommand login_cmd = new SqlCommand("SELECT lastName, firstName, internalEmail, a.accessLevelId, accessLevel " +
					"FROM employees AS a " +
					"INNER JOIN dbo.employeeAccessLevel AS b ON a.accessLevelId = b.accessLevelId " +
					"WHERE userName = @userName", login_con);

				//parameterize to prevent sql injection attacks
				login_cmd.Parameters.AddWithValue("@userName", username);

				login_con.Open();

				//instantiate data reader to deal with data returned by sql query
				SqlDataReader login_rdr = login_cmd.ExecuteReader();
				string name = null;
				string email = null;
				int accesslevel = 0;
				string accesslevel_string = null;

				while (login_rdr.Read())
				{
					name = login_rdr.GetValue(1).ToString() + " " + login_rdr.GetValue(0).ToString();
					email = login_rdr.GetValue(2).ToString();
					accesslevel = Convert.ToInt32(login_rdr.GetValue(3));
					accesslevel_string = login_rdr.GetValue(4).ToString();
				}

				//don't forget to close sql connection at the end!
				login_rdr.Close();
				login_con.Close();

				return (username, name, email, accesslevel, accesslevel_string);
			}
		}
		//function to store user data in server-side session storage (called upon login)
		public void StoreUserData(string username, string name, string email, int accesslevel, string accesslevel_string)
		{
			HttpContext.Session.SetString("username", username);
			HttpContext.Session.SetString("name", name);
			HttpContext.Session.SetString("email", email);
			HttpContext.Session.SetInt32("accesslevel", accesslevel);
			HttpContext.Session.SetString("accesslevel_string", accesslevel_string);
			HttpContext.Session.SetBoolean("loggedin", true);
		}
		//determines what happens when "login" button is pressed
		public IActionResult OnPostSubmit()
		{
			//get login data
			(string username, string name, string email, int accesslevel, string accesslevel_string) = Login();
			//store user data in session storage
			StoreUserData(username, name, email, accesslevel, accesslevel_string);
			//if user has been redirected to login page, redirect them backl where they came from after logging in (if token = true)
			//else redirect to main menu based on access level
			bool token = Convert.ToBoolean(HttpContext.Session.GetBoolean("loginredirecttoken"));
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
		//determine what happens when "login as different user" button is pressed
		public IActionResult OnPostDifferentUser()
		{
			return new RedirectToPageResult("/LoginLogout/CustomLogin");
		}
		//used to display access level in full (ie. not an abbreviation eg. admin --> administrator)
		public string AccessLevelLong(string accesslevel)
		{
			switch (accesslevel)
			{
				case "Tech":
					accesslevel = "Technician";
					break;
				case "Eng":
					accesslevel = "Engineer";
					break;
				case "Cell":
					accesslevel = "TestCell";
					break;
				case "Calib":
					accesslevel = "Calibration";
					break;
				case "Admin":
					accesslevel = "Administrator";
					break;
			}
			return accesslevel;
		}
	}
}