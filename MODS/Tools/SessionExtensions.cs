using System;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using MODS.Tools;
using MODS.TestEngDbModels;

namespace MODS.Tools
{
	public static class SessionExtensions
	{
		//functions to get and set boolean values in server-side session storage
		public static bool? GetBoolean(this ISession session, string key)
		{
			var data = session.Get(key);
			if (data == null)
			{
				return null;
			}
			return BitConverter.ToBoolean(data, 0);
		}
		public static void SetBoolean(this ISession session, string key, bool value)
		{
			session.Set(key, BitConverter.GetBytes(value));
		}
		//functions to get and set complex objects (eg arrays) in session --> https://www.talkingdotnet.com/store-complex-objects-in-asp-net-core-session/
		public static T GetObject<T>(this ISession session, string key)
		{
			var value = session.GetString(key);
			return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
		}
		public static void SetObject(this ISession session, string key, object value)
		{
			session.SetString(key, JsonConvert.SerializeObject(value));
		}
	}
}
