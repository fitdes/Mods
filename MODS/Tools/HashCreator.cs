using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;

namespace MODS.Tools
{
	//class to randomly generate variable length hash codes to be used in password reset emails and forms
	public class HashCreator
	{
		public string CreateRNGHash(int length)
		{
			const string valid_characters = "abcdefghijklmnopqrtsuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			string hash = "";
			using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
			{
				while (hash.Length != length)
				{
					byte[] hash_byte = new byte[1];
					crypto.GetBytes(hash_byte);
					char hash_character = (char)hash_byte[0];
					if (valid_characters.Contains(hash_character))
					{
						hash += hash_character;
					}
				}
			}
			return hash;
		}
		public static string CreateSHA2_512Hash(string word)
		{
			byte[] word_byte = Encoding.ASCII.GetBytes(word);
			SHA512Managed sha = new SHA512Managed();
			byte[] encrypted_byte = sha.ComputeHash(word_byte);
			string encrypted_word = Encoding.ASCII.GetString(encrypted_byte);
			return encrypted_word;
		}
	}
}
