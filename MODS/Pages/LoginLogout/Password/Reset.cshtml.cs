using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Net.Mail;
using MODS.Tools;
using System.Collections.Generic;
using MODS.Services;

namespace MODS.Pages.LoginLogout.Password
{
	public class ResetModel : PageModel
    {
		[BindProperty]
		[Required(ErrorMessage = "Required")]
		public string Email { get; set; }

		//get user data from sql db based on email entered to inlcude in email message
		public (string userName, string name) GetUserInfo()
		{
			List<SqlColumn> columns = new List<SqlColumn>
			{
				new SqlColumn { Name = "(firstName + ' ' + lastName)" },
				new SqlColumn { Name = "userName" }
			};
			List<SqlTable> tables = new List<SqlTable>
			{
				new SqlTable { Name = "employees" }
			};
			List<SqlFilter> filters = new List<SqlFilter>
			{
				new SqlFilter { Type = "internalEmail", Value = Email }
			};
			SqlQueries sql = new SqlQueries();
			string query = sql.Select(columns) + sql.From(tables) + sql.Where(filters) + SqlQueries.End;
			using (SqlConnection resetPasswordCheckEmailCon = new SqlConnection())
			{
				sql.Connect(resetPasswordCheckEmailCon);
				List<string> data = sql.ExecuteList(resetPasswordCheckEmailCon, query, columns, filters);
				return (data[0], data[1]);
			}
		}
		//create unique link to go in email
		public string CreateLink(string hash)
		{
			string domain = Request.Scheme + "://" + Request.Host + Request.PathBase;
			string siteArea = "/LoginLogout/Password/NewPasswordEntry/";
			string link = domain + siteArea + hash;
			return link;
		}
		//store randomly generated 64-character hash in sql table to later be able to check it when user follows pw reset link
		public void StoreHash(string userName, string hash)
		{
			List<SqlColumn> columns = new List<SqlColumn>
			{
				new SqlColumn { Name = "employeeId", Join = "a" },
				new SqlColumn { Name = "hash", Parameterized = true, Value = hash }
			};
			List<SqlTable> tables = new List<SqlTable>
			{
				new SqlTable { Name = "employees", Alias = "a" }
			};
			List<SqlFilter> filters = new List<SqlFilter>
			{
				new SqlFilter { Type = "userName", Join = "a", Value = userName }
			};
			SqlQueries sql = new SqlQueries();
			string query = sql.Insert(columns, "employeePasswordResets") + sql.Select(columns) + sql.From(tables) + sql.Where(filters) + SqlQueries.End;
			using (SqlConnection resetPasswordStoreHashcon = new SqlConnection())
			{
				sql.Connect(resetPasswordStoreHashcon);
				sql.ExecuteVoid(resetPasswordStoreHashcon, query, columns, filters);
			}
		}
		//send email to user containing unique pw reset link
		public void SendEmail(string userName, string name, string link)
		{
			var mailBody = $"Hello {userName}/{name}," + Environment.NewLine + Environment.NewLine +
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
			msg.Body = mailBody;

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
				(string name, string userName) = GetUserInfo();
				//check email is valid (else sql query returns no data)
				if (!string.IsNullOrEmpty(userName))
				{
					//randomly generate 64-character hash (using external class --> see "Tools" folder)
					HashCreator hashcreator = new HashCreator();
					string hash = hashcreator.CreateRNGHash(64);
					//create reset link using hash
					string link = CreateLink(hash);
					//store hash in db
					StoreHash(userName, hash);
					//send email to user
					SendEmail(userName, name, link);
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