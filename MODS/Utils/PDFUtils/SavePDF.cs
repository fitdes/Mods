using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using UtilitiesExtensionsLib.Utilities;

namespace MODS.Utils.PDFUtils
{
    public static class SavePDF
    {
        public static byte[] SaveFromFile(IFormFile file, Microsoft.AspNetCore.Hosting.IHostingEnvironment env)
        {
            byte[] pdfBytes = FileToByteArray.Convert(file);
            var webRoot = env.WebRootPath + "\\pdf\\";
            var fullPath = Path.Combine(webRoot, Path.GetFileName(file.FileName));
            try
            {
                File.WriteAllBytes(fullPath, pdfBytes);
            }
            catch (System.Exception)
            {

            }

            return pdfBytes;
        }
        public static void SaveFromByteArray(byte[] pdfBytes, string pdfName, Microsoft.AspNetCore.Hosting.IHostingEnvironment env)
        {
            //need to add title field to database tables where pdf byte arrays are stored
            var webRoot = env.WebRootPath + "\\pdf\\";
            var fullPath = Path.Combine(webRoot, Path.GetFileName(pdfName));
            File.WriteAllBytes(fullPath, pdfBytes);
        }
        public static void DeleteByName(string pdfName, Microsoft.AspNetCore.Hosting.IHostingEnvironment env)
        {
            //get path
            var webRoot = env.WebRootPath + "\\pdf\\";
            var fullPath = Path.Combine(webRoot, Path.GetFileName(pdfName));
            //delete
            try
            {
                File.Delete(fullPath);
            }
            catch (System.Exception)
            {

            }
        }
    }
}