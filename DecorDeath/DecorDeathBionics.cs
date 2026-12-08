using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Database;
using STRINGS;
using UnityEngine;

namespace DecorDeath
{
	// Token: 0x02000007 RID: 7
	//[NullableContext(1)]
	//[Nullable(0)]
	internal static class DecorDeathBionics
	{

		//[Nullable(2)]
		public static SkillPerk RoseQuartzLensesPerk { get; private set; }

		public static void Initialize()
		{
			if (!DlcManager.IsContentSubscribed("DLC3_ID"))
			{
				return;
			}
			SkillPerks skillPerks = Db.Get().SkillPerks;
			Skills skills = Db.Get().Skills;
			if (!skillPerks.Exists("DecorDeathRoseQuartzLenses"))
			{
				skillPerks.Add(new SimpleSkillPerk("DecorDeathRoseQuartzLenses", "75% Uninspired and Jaded penalty reduction", DlcManager.DLC3));
			}
			DecorDeathBionics.RoseQuartzLensesPerk = skillPerks.Get("DecorDeathRoseQuartzLenses");
			if (skills.Exists("DecorDeathBionicsD3"))
			{
				return;
			}
			Skill resource = new Skill("DecorDeathBionicsD3", DecorDeathBionics.RoseQuartzLensesName, "Allows Bionic Duplicants to partially tolerate the effects of poor decor.", 2, "hat_role_gainingboosters2", "skillbadge_bionic_booster2", Db.Get().SkillGroups.BionicSkills.Id, new List<SkillPerk>(1)
			{
				DecorDeathBionics.RoseQuartzLensesPerk
			}, new List<string>(1)
			{
				skills.BionicsD2.Id
			}, GameTags.Minions.Models.Bionic.Name, DlcManager.DLC3, null);
			skills.Add(resource);
		}

		public static bool HasRoseQuartzLenses(GameObject gameObject)
		{
			if (DecorDeathBionics.RoseQuartzLensesPerk != null)
			{
				MinionResume component = gameObject.GetComponent<MinionResume>();
				return ((component != null) ? new bool?(component.HasPerk(DecorDeathBionics.RoseQuartzLensesPerk)) : null) ?? false;
			}
			return false;
		}

		public const string RoseQuartzLensesPerkId = "DecorDeathRoseQuartzLenses";

		public const string RoseQuartzLensesSkillId = "DecorDeathBionicsD3";

		private static readonly string RoseQuartzLensesName = UI.FormatAsLink("Rose Quartz Lenses", "DecorDeathBionicsD3");

		private const string RoseQuartzLensesSkillDescription = "Allows Bionic Duplicants to partially tolerate the effects of poor decor.";

		private const string RoseQuartzLensesPerkDescription = "75% Uninspired and Jaded penalty reduction";
	}
}
