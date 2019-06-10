using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.PDFUtils
{
	public static class SavePDF
	{
		public static void SaveFromFile(IFormFile file, IHostingEnvironment env)
		{
			byte[] pdfBytes = FileToByteArray.Convert(file);
			var webRoot = env.WebRootPath + "\\pdf\\";
			string pdfName = Path.GetFileName(file.FileName);	//use this not just file.FileName to avoid taking path as part of name (in IE)
			var fullPath = Path.Combine(webRoot, pdfName);
			File.WriteAllBytes(fullPath, pdfBytes);
		}
		public static void SaveFromByteArray(byte[] pdfBytes, string pdfName, IHostingEnvironment env)
		{
			//need to add title field to database tables where pdf byte arrays are stored
			var webRoot = env.WebRootPath + "\\pdf\\";
			var fullPath = Path.Combine(webRoot, pdfName);
			File.WriteAllBytes(fullPath, pdfBytes);
		}
	}
}