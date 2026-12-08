using HarmonyLib;
using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;

namespace DecorLights
{
    [HarmonyPatch(typeof(Localization), "Initialize")]
    public static class Localization_Initialize_Patch
    {
        public static void Postfix()
        {
            try
            {
                string currentLanguageCode = Localization.GetCurrentLanguageCode();
                if (!string.IsNullOrEmpty(currentLanguageCode))
                {
                    string text = ResolvePoPath(
                        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "translations"),
                        currentLanguageCode);
                    if (text != null)
                    {
                        Dictionary<string, string> dictionary =
                            Localization.ExtractTranslatedStrings(File.ReadAllLines(text), true);
                        Localization.OverloadStrings(dictionary);
                        foreach (KeyValuePair<string, string> kv in dictionary)
                            Strings.Add(new string[] { kv.Key, kv.Value });
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DecorEssentials] Localization failed: " + ex.ToString());
            }
        }

        private static string ResolvePoPath(string translationsDir, string code)
        {
            string text = Path.Combine(translationsDir, code + ".po");
            if (File.Exists(text)) return text;

            string text2 = code.ToLowerInvariant().Replace('_', '-');
            int num = text2.IndexOf('-');
            if (num > 0)
            {
                string text3 = Path.Combine(translationsDir, text2.Substring(0, num) + ".po");
                if (File.Exists(text3)) return text3;
            }
            return null;
        }
    }
}