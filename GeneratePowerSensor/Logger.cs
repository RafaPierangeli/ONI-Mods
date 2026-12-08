using System;

namespace CommonLib
{
	public static class Logger
	{

		public static void LogInit(string mod, int version)
		{
			Console.WriteLine(string.Format("{0} Loaded << {1} >> with version << {2} >>", Logger.Timestamp(), mod, version));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000023E6 File Offset: 0x000005E6
		public static void Log(string mod, string message)
		{
			Console.WriteLine(string.Concat(new string[]
			{
				Logger.Timestamp(),
				" <<-- ",
				mod,
				" -->> ",
				message
			}));
		}

		private static string Timestamp()
		{
			return System.DateTime.UtcNow.ToString("[HH:mm:ss.fff]");
		}
	}
}
