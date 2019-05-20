using Microsoft.AspNetCore.Http;
using UAParser;

namespace MODS.Tools
{
	public static class BrowserCheck
	{
		public static bool CheckBrowserType()
		{
			bool redirectBrowser = false;
			HttpContextAccessor http = new HttpContextAccessor();
			var uaParser = Parser.GetDefault();
			string userAgent = http.HttpContext.Request.Headers["User-Agent"].ToString();
			ClientInfo clientInfo = uaParser.Parse(userAgent);
			string browserFamily = clientInfo.UserAgent.Family;
			http.HttpContext.Session.SetString("loginData_browserType", browserFamily);
			if (browserFamily != "IE" && browserFamily != "InternetExplorer" && browserFamily != "Chrome" && browserFamily != "Firefox")
			{
				redirectBrowser = true;
			}
			return redirectBrowser;
		}
	}
}