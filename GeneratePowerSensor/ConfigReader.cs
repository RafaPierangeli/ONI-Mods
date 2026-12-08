using System;
using System.IO;
using Newtonsoft.Json;

namespace CommonLib
{
	// Token: 0x0200000C RID: 12
	public static class ConfigReader
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00002E1C File Offset: 0x0000101C
		public static T ReadConfig<T>(string executingAssemblyPath, string configFileName = "Config.json")
		{
			string directoryName = Path.GetDirectoryName(executingAssemblyPath);
			if (directoryName == null)
			{
				T result = default(T);
				return result;
			}
			string path = Path.Combine(directoryName, configFileName);
			T result2;
			try
			{
				using (StreamReader streamReader = new StreamReader(path))
				{
					result2 = JsonConvert.DeserializeObject<T>(streamReader.ReadToEnd());
				}
			}
			catch (Exception)
			{
				T result = default(T);
				return result;
			}
			return result2;
		}
	}
}
