using System;
using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace DietVariety
{
	internal class ModInfo : UserMod2
	{

		public override void OnLoad(Harmony harmony)
		{
			base.OnLoad(harmony);
			this.InitalizePlib();
		}

		private void InitalizePlib()
		{
			PUtil.InitLibrary(true);
			new POptions().RegisterOptions(this, typeof(Settings));
			Settings.PLib_Initalize();
			
		}
	}
}
