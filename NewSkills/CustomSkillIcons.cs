using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace NewSkills
{
	public static class CustomSkillIcons
	{
		public static void LoadIcons()
		{
			CustomSkillIcons.AddIcon("skillbadge_LongReachSkill1", "assets/skillbadge_LongReachSkill1.png");
			CustomSkillIcons.AddIcon("skillbadge_NoSuitSwimPenalty", "assets/skillbadge_NoSuitSwimPenalty.png");
			CustomSkillIcons.AddIcon("skillbadge_JoyPeaks", "assets/skillbadge_JoyPeaks.png");
			CustomSkillIcons.AddIcon("skillbadge_stay_calm", "assets/skillbadge_stay_calm.png");
			CustomSkillIcons.AddIcon("skillbadge_role_cooking3", "assets/skillbadge_role_cooking3.png");
			CustomSkillIcons.AddIcon("skillbadge_lead_skin", "assets/skillbadge_lead_skin.png");
			CustomSkillIcons.AddIcon("skillbadge_atomic_metabolism", "assets/skillbadge_atomic_metabolism.png");
			CustomSkillIcons.AddIcon("skillbadge_style", "assets/skillbadge_style.png");
			CustomSkillIcons.AddIcon("skillbadge_stimulus", "assets/skillbadge_stimulus.png");
			CustomSkillIcons.AddIcon("digIcon_4", "assets/digIcon_4.png");
			CustomSkillIcons.AddIcon("skillbadge_digging1", "assets/skillbadge_digging1.png");
			CustomSkillIcons.AddIcon("skillbadge_digging2", "assets/skillbadge_digging2.png");
			CustomSkillIcons.AddIcon("skillbadge_digging3", "assets/skillbadge_digging3.png");
			CustomSkillIcons.AddIcon("hat_stymulus", "assets/hat_stymulus.png");
		}

		private static void AddIcon(string id, string filePath)
		{
			try
			{
				string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), filePath);
				global::Debug.Log("[NewSkills] Full path for icon '" + id + "': " + text);
				if (!File.Exists(text))
				{
					global::Debug.LogWarning("[NewSkills] Icon file not found: " + text);
				}
				else
				{
					Texture2D texture2D = new Texture2D(2, 2);
					texture2D.LoadImage(File.ReadAllBytes(text));
					texture2D.filterMode = FilterMode.Bilinear;
					Sprite value = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), Vector2.zero);
					Assets.Sprites.Add(new HashedString(id), value);
				}
			}
			catch (Exception ex)
			{
				global::Debug.LogError("[NewSkills] Failed to load icon '" + id + "': " + ex.Message);
			}
		}
	}
}
