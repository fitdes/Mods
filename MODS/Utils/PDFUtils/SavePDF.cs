using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.PDFUtils
{
<<<<<<< HEAD
    public static class SavePDF
    {
        public static byte[] SaveFromFile(IFormFile file, IHostingEnvironment env)
        {
            byte[] pdfBytes = FileToByteArray.Convert(file);
            var webRoot = env.WebRootPath + "\\pdf\\";
            var fullPath = Path.Combine(webRoot, Path.GetFileName(file.FileName));
            File.WriteAllBytes(fullPath, pdfBytes);
            return pdfBytes;
        }
        public static void SaveFromByteArray(byte[] pdfBytes, string pdfName, IHostingEnvironment env)
        {
            //need to add title field to database tables where pdf byte arrays are stored
            var webRoot = env.WebRootPath + "\\pdf\\";
            var fullPath = Path.Combine(webRoot, Path.GetFileName(pdfName));
            File.WriteAllBytes(fullPath, pdfBytes);
        }
        public static void DeleteByName(string pdfName, IHostingEnvironment env)
        {
            //get path
            var webRoot = env.WebRootPath + "\\pdf\\";
            var fullPath = Path.Combine(webRoot, Path.GetFileName(pdfName));
            //delete
            File.Delete(fullPath);
        }
    }
=======
	public static class SavePDF
	{
		public static byte[] SaveFromFile(IFormFile file, IHostingEnvironment env)
		{
			byte[] pdfBytes = FileToByteArray.Convert(file);
			var webRoot = env.WebRootPath + "\\pdf\\";
			var fullPath = Path.Combine(webRoot, Path.GetFileName(file.FileName));
			File.WriteAllBytes(fullPath, pdfBytes);
			return pdfBytes;
		}
		public static void SaveFromByteArray(byte[] pdfBytes, string pdfName, IHostingEnvironment env)
		{
			//need to add title field to database tables where pdf byte arrays are stored
			var webRoot = env.WebRootPath + "\\pdf\\";
			var fullPath = Path.Combine(webRoot, Path.GetFileName(pdfName));
			File.WriteAllBytes(fullPath, pdfBytes);
		}
		public static void DeleteByName(string pdfName, IHostingEnvironment env)
		{
			//get path
			var webRoot = env.WebRootPath + "\\pdf\\";
			var fullPath = Path.Combine(webRoot, Path.GetFileName(pdfName));
			//delete
			File.Delete(fullPath);
		}
	}
>>>>>>> origin/Ben's_Branch
}