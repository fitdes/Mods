using Microsoft.AspNetCore.Http;
using UAParser;

namespace UtilitiesExtensionsLib.Utilities
{
	public static class BrowserCheck
	{
		public static bool IEChromeFirefox(string sessionName)
		{
			bool redirectBrowser = false;
			HttpContextAccessor http = new HttpContextAccessor();
			var uaParser = Parser.GetDefault();
			string userAgent = http.HttpContext.Request.Headers["User-Agent"].ToString();
			ClientInfo clientInfo = uaParser.Parse(userAgent);
			string browserFamily = clientInfo.UserAgent.Family;
			http.HttpContext.Session.SetString(sessionName, browserFamily);
			if (browserFamily != "IE" && browserFamily != "InternetExplorer" && browserFamily != "Chrome" && browserFamily != "Firefox")
			{
				redirectBrowser = true;
			}
			return redirectBrowser;
		}
	}
}