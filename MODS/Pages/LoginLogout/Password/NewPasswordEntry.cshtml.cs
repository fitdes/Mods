using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using MODS.Tools;

namespace MODS.Pages.LoginLogout.Password
{
    public class NewPasswordEntryModel : PageModel
    {
		[BindProperty]
		[Required(ErrorMessage = "Required")]
		public string PageUsername { get; set; }

		[BindProperty]
		public PasswordChange NewPassword { get; set; }

		//check hash code in web address (as sent to user in reset email) against hash stored in database
		public bool CheckHash(string page_hash)
		{
			string username = PageUsername;

			using (SqlConnection newpw_hashcheck_con = new SqlConnection())
			{
				newpw_hashcheck_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				//query username in hash table, select most recent hash code
				SqlCommand newpw_hashcheck_cmd = new SqlCommand("SELECT TOP 1 Hash, Expiry " +
					"FROM employeePasswordResets AS a " +
					"INNER JOIN dbo.employees AS b ON a.employeeId = b.employeeId " +
					"WHERE userName = @username " +
					"ORDER BY resetId DESC", newpw_hashcheck_con);

				newpw_hashcheck_cmd.Parameters.AddWithValue("@username", username);

				newpw_hashcheck_con.Open();

				SqlDataReader newpw_hashcheck_rdr = newpw_hashcheck_cmd.ExecuteReader();
				string db_hash = null;
				string expiry_string = null;

				while (newpw_hashcheck_rdr.Read())
				{
					db_hash = newpw_hashcheck_rdr.GetValue(0).ToString();
					expiry_string = newpw_hashcheck_rdr.GetValue(1).ToString();
				}
				newpw_hashcheck_rdr.Close();
				newpw_hashcheck_con.Close();

				bool hash_valid = false;
				DateTime expiry = Convert.ToDateTime(expiry_string);
				if (expiry.Year == 0001)	//if query returns no data, set expiry date as current time (ensures error message is correct)
				{
					expiry = DateTime.Now;
				}
				//check if hash is still valid (generated <24 hours ago)
				if ((DateTime.Now - expiry).TotalDays < 1)
				{
					//check hash string is not empty
					if (!string.IsNullOrEmpty(db_hash))
					{
						//check hash in page address matches that stored in db
						if (page_hash == db_hash)
						{
							hash_valid = true;
						}
						else
						{
							ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Invalid/Expired";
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
					ViewData["Error"] = "Password Reset Unsuccessful - Password Reset Code Invalid/Expired";
					ViewData["NewLink"] = "<a href=\"/LoginLogout/Password/Reset\">Click Here To Get a New Reset Code</a>";
				}
				return hash_valid;
			}
		}

		public void UpdatePassword()
		{
			string username = PageUsername;
			string password1 = NewPassword.NewPassword1;
			string password2 = NewPassword.NewPassword2;
			//if new passwords entered match
			if (password1 == password2)
			{
				HashCreator hc = new HashCreator();
				string password_encrypted = hc.CreateSHA2_512Hash(password1);
				using (SqlConnection newpw_pwchange_con = new SqlConnection())
				{
					newpw_pwchange_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

					//update main sql table with new password
					SqlCommand newpw_pwchange_cmd = new SqlCommand("UPDATE employees " +
						"SET passwordEncrypted = @password " +
						"WHERE userName = @username", newpw_pwchange_con);

					newpw_pwchange_cmd.Parameters.AddWithValue("@password", password_encrypted);
					newpw_pwchange_cmd.Parameters.AddWithValue("@username", username);

					newpw_pwchange_con.Open();

					newpw_pwchange_cmd.ExecuteNonQuery();

					newpw_pwchange_con.Close();
				}
			}
		}

        public IActionResult OnPost()
        {
			if (ModelState.IsValid)
			{
				//get hash string from page address
				string hash = RouteData.Values["id"].ToString();
				//check hash against db
				bool hash_valid = CheckHash(hash);
				//if hash is valid
				if (hash_valid ==  true)
				{
					//display success message with link to login page
					UpdatePassword();
					ViewData["loginform"] = true;
					return Page();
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
		//determine what happens when login button on success message is pressed
		public IActionResult OnPostRedirect()
		{
			return new RedirectToPageResult("/LoginLogout/CustomLogin");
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