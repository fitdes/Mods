using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Net.Mail;
using MODS.Tools;

namespace MODS.Pages.LoginLogout.Password
{
	public class ResetModel : PageModel
    {
		[BindProperty]
		[Required(ErrorMessage = "Required")]
		public string Email { get; set; }

		//get user data from sql db based on email entered to inlcude in email message
		public (string username, string name) GetUserInfo()
		{
			using (SqlConnection reset_getinfo_con = new SqlConnection())
			{
				reset_getinfo_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				SqlCommand reset_getinfo_cmd = new SqlCommand("SELECT lastName, firstName, userName " +
					"FROM employees " +
					"WHERE internalEmail = @email", reset_getinfo_con);

				reset_getinfo_cmd.Parameters.AddWithValue("@email", Email);	//paramaterize with value from form

				reset_getinfo_con.Open();

				SqlDataReader reset_getinfo_rdr = reset_getinfo_cmd.ExecuteReader();
				string name = null;
				string username = null;

				while (reset_getinfo_rdr.Read())
				{
					name = reset_getinfo_rdr.GetValue(1).ToString() + " " + reset_getinfo_rdr.GetValue(0).ToString();
					username = reset_getinfo_rdr.GetValue(2).ToString();
				}
				reset_getinfo_rdr.Close();
				reset_getinfo_con.Close();

				return (name, username);
			}
		}
		//create unique link to go in email
		public string CreateLink(string hash)
		{
			string domain = Request.Scheme + "://" + Request.Host + Request.PathBase;
			string sitearea = "/LoginLogout/Password/NewPasswordEntry/";
			string link = domain + sitearea + hash;
			return link;
		}
		//store randomly generated 64-character hash in sql table to later be able to check it when user follows pw reset link
		public void StoreHash(string username, string hash)
		{
			string username_set = username;
			string hash_set = hash;

			using (SqlConnection reset_storehash_con = new SqlConnection())
			{
				reset_storehash_con.ConnectionString = ("Data source=" + SqlInfo.Source + ";" +
					"user id=" + SqlInfo.UserID + ";" +
					"password=" + SqlInfo.PassWord + ";" +
					"database=" + SqlInfo.DataBase + ";" +
					"Connect Timeout=10;");

				SqlCommand reset_storehash_cmd = new SqlCommand("INSERT INTO employeePasswordResets (employeeId, hash)" +
					"SELECT a.employeeId, @hash " +
					"FROM dbo.employees AS a " +
					"WHERE a.userName = @userName", reset_storehash_con);

				reset_storehash_cmd.Parameters.AddWithValue("@userName", username_set);
				reset_storehash_cmd.Parameters.AddWithValue("@hash", hash_set);

				reset_storehash_con.Open();

				reset_storehash_cmd.ExecuteNonQuery();

				reset_storehash_con.Close();
			}
		}
		//send email to user containing unique pw reset link
		public void SendEmail(string username, string name, string link)
		{
			var mail_body = $"Hello {username}/{name}," + Environment.NewLine + Environment.NewLine +
							"You recently requested a password reset for your MODS account." + Environment.NewLine +
							"Follow the link below to reset your password:" + Environment.NewLine + Environment.NewLine +
							$"{link}" + Environment.NewLine + Environment.NewLine +
							"If you have been sent multiple password reset links, use only the most recent one." + Environment.NewLine +
							"Password reset links expire 1 day (24 hours) after the request is made." + Environment.NewLine + Environment.NewLine +
							"If you didn't request this password reset, ignore this message." + Environment.NewLine + Environment.NewLine +
							"Please don't reply to this message as this inbox is not monitored.";

			string sender = "mods.password.reset@gb.mahle.com";

			MailMessage msg = new MailMessage();
			msg.From = new MailAddress(sender, "MODS Password Reset");
			msg.To.Add(new MailAddress(Email));
			msg.Subject = "Your MODS Password Reset Link";
			msg.Body = mail_body;

			SmtpClient client = new SmtpClient	//mail client
			{
				Host = "dest-smtp.itc.global.mahle",
			};
			client.Send(msg);
			client.Dispose();
			//reset email will work when site is running on server --> server needs to have permission to access smtp server from its ip address
		}
		
        public void OnPost()
        {
			if (ModelState.IsValid == true)
			{
				(string name, string username) = GetUserInfo();
				//check email is valid (else sql query returns no data)
				if (!string.IsNullOrEmpty(username))
				{
					//randomly generate 64-character hash (using external class --> see "Tools" folder)
					HashCreator hashcreator = new HashCreator();
					string hash = hashcreator.CreateRNGHash(64);
					//create reset link using hash
					string link = CreateLink(hash);
					//store hash in db
					StoreHash(username, hash);
					//send email to user
					SendEmail(username, name, link);
					//set flag to hide "send email" button
					ViewData["EmailSent"] = "Password Reset Email Sent" + "<br>" + 
						"Password Reset Links Expire After 24 Hours";
					ViewData["ButtonHide"] = true;
				}
				else
				{
					ViewData["Error"] = "Email Not Recognised";
				}
			}
		}
    }
}