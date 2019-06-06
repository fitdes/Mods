using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Pages.PDFStorage
{
	public static class PDF
	{
		public static void Save(IFormFile file, IHostingEnvironment env)
		{
			byte[] pdfBytes = FileToByteArray.Convert(file);
			var webRoot = env.WebRootPath + "\\pdf\\";
			string pdfName = file.FileName;
			var fullPath = Path.Combine(webRoot, pdfName);
			File.WriteAllBytes(fullPath, pdfBytes);
		}
	}
}
