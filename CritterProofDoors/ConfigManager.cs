using System;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace CritterProofDoors
{
	internal class ConfigManager
	{

		public T LoadConfig<T>(T config)
		{
			try
			{
				string path = Path.Combine(this.assemblyPath, this.configFileName);
				if (!File.Exists(path))
				{
					//LogManager.Log("Config doesn't exist, therefore creating config.");
					this.SaveConfig(config);
					return config;
				}
				T t = JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
				this.SaveConfig(t);
				return t;
			}
			catch (Exception ex)
			{
				string str = "Error when loading config file:";
				Exception ex2 = ex;
				//LogManager.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
			}
			return config;
		}

		public void SaveConfig(object config)
		{
			try
			{
				string contents = JsonConvert.SerializeObject(config, Formatting.Indented);
				File.WriteAllText(Path.Combine(this.assemblyPath, this.configFileName), contents);
			}
			catch (Exception ex)
			{
				string str = "Error when saving config file:";
				Exception ex2 = ex;
				//LogManager.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		private string configFileName = "Config.json";

		private string assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
	}
}
