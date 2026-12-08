using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using KMod;
using STRINGS;

namespace PowerSensor
{
	// Token: 0x0200014B RID: 331
	public static class LocalisationUtil
{
    public static void ManualTranslationPatch(Harmony harmony, Type type)
		{
			LocalisationUtil.stringType = type;
			MethodInfo original = AccessTools.Method("Localization, Assembly-CSharp:Initialize", null, null);
			MethodInfo method = AccessTools.Method(typeof(LocalisationUtil), "Postfix", null, null);
			harmony.Patch(original, null, new HarmonyMethod(method), null, null);
		}

    public static void Postfix()
		{
			if (LocalisationUtil.stringType != null)
			{
				LocalisationUtil.Translate(LocalisationUtil.stringType, true);
			}
		}


public static void Translate(Type root, bool generateTemplate = false)
		{
			Localization.RegisterForTranslation(root);
			LocalisationUtil.OverLoadStrings();
			LocString.CreateLocStringKeys(root, null);
			if (generateTemplate)
			{
				string text = Path.Combine(ModPath, "translations");
				Directory.CreateDirectory(text);
				Localization.GenerateStringsTemplate(root, Path.Combine(Manager.GetDirectory(), "strings_templates"));
				Localization.GenerateStringsTemplate(root.Namespace, Assembly.GetExecutingAssembly(), Path.Combine(ModPath, "translation_template.pot"), null);
				Localization.GenerateStringsTemplate(root.Namespace, Assembly.GetExecutingAssembly(), Path.Combine(text, "translation_template.pot"), null);
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00024BA8 File Offset: 0x00022DA8
		private static void OverLoadStrings()
		{
			Localization.Locale locale = Localization.GetLocale();
			string text = (locale != null) ? locale.Code : null;
			if (text.IsNullOrWhiteSpace())
			{
				return;
			}
			string path = Path.Combine(ModPath, "translations", Localization.GetLocale().Code + ".po");
			if (File.Exists(path))
			{
				Localization.OverloadStrings(Localization.LoadStringsFile(path, false));
				Debug.Log("Found translation file for " + text + ".");
			}
		}

        public static string ModPath
		{
			get
			{
				return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			}
		}

        private static Type stringType;

}
}