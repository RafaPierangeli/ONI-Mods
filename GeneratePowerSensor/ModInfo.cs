using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using KMod;
//using STRINGS.MOD_GENERATEPOWERSENSOR;
using PowerSensorText;
using UnityEngine;

namespace PowerSensor
{

	public class ModInfo : UserMod2
	{

		public override void OnLoad(Harmony harmony)
		{
			harmony.PatchAll();
			
		}


		public static string Name = "Generate Power sensors";

		public static int Version = 2;
	}
}
