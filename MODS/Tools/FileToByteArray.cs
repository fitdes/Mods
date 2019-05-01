using Microsoft.AspNetCore.Http;
using System.IO;

namespace MODS.Tools
{
	public static class FileToByteArray
	{
		public static byte[] Convert(IFormFile file)
		{
			byte[] fileBytes = null;
			if (file.Length > 0)
			{
				using (var ms = new MemoryStream())
				{
					file.CopyTo(ms);
					fileBytes = ms.ToArray();
				}
			}
			return fileBytes;
		}
	}
}
