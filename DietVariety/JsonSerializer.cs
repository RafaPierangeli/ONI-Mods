using System;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace DietVariety
{
	internal class JsonSerializer<T>
	{
		public static string GetDefaultName()
		{
			return string.Format("{0}.json", typeof(T).ToString());
		}

		public static string GetDefaultPath()
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetAssembly(typeof(T)).Location);
			string defaultName = JsonSerializer<T>.GetDefaultName();
			return Path.Combine(directoryName, defaultName);
		}

		public static void Serialize(T data, string path = "")
		{
			if (string.IsNullOrEmpty(path))
			{
				path = JsonSerializer<T>.GetDefaultPath();
			}
			using (StreamWriter streamWriter = new StreamWriter(path))
			{
				string value = JsonConvert.SerializeObject(data, Formatting.Indented);
				streamWriter.Write(value);
			}
		}

		public static T Deserialize(string path = "")
		{
			if (string.IsNullOrEmpty(path))
			{
				path = JsonSerializer<T>.GetDefaultPath();
			}
			T result;
			try
			{
				using (StreamReader streamReader = new StreamReader(path))
				{
					result = JsonConvert.DeserializeObject<T>(streamReader.ReadToEnd());
				}
			}
			catch (Exception ex)
			{
				Debug.Log(ex.Message);
				result = default(T);
			}
			return result;
		}
	}
}
