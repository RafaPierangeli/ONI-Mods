using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Database;
using PeterHan.PLib.Options;
using System.Reflection;

namespace DecorLights
{
	public class DecorLightsMod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			
			base.OnLoad(harmony);
			PUtil.InitLibrary();
            //ConfigsClass.ReadSettings();
			//LocString.CreateLocStringKeys(typeof(ModStrings));
            //new POptions().RegisterOptions(this, typeof(ModConfig));
            new PLocalization().Register();
		}
	}
}