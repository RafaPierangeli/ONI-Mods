using System;
using Klei.AI;
using System.Collections.Generic;
using Database;
using HarmonyLib;
using TUNING;

namespace NewSkills
{
	[HarmonyPatch(typeof(Db), "Initialize")]
	public static class Patch_AddCustomPerksAndAddCustomSkills
	{

		public static void Postfix()
		{
			if (Patch_AddCustomPerksAndAddCustomSkills.patched)
			{
				Debug.Log("[LongReachSkill] Already patched!");
				return;
			}
			AddCustomChoreGroup();
			AddCustomSkillGroup();
			Patch_AddCustomPerksAndAddCustomSkills.patched = true;
			CustomSkillIcons.LoadIcons();
			HatRegistration.RegisterAll();
			AddCustomPerks();
			AddCustomTrais();
			AddCustomSkills();
			ReorderSkillGroups();
			RebalanceSkills();
		}

		public static void RebalanceSkills()
		{
			var skills = Db.Get().Skills;
			skills.Engineering1.priorSkills = new List<string> { skills.Technicals2.Id, skills.Building2.Id };
			skills.Cooking3.badge = "skillbadge_role_cooking3";
			skills.ThermalSuits.priorSkills = new List<string>();
			skills.ThermalSuits.tier = 0;
			skills.ThermalSuits.badge = "skillbadge_role_suits1";
			skills.Suits1.tier = 1;
			skills.Suits1.badge = "skillbadge_role_suits2";
		}

		public static void AddCustomChoreGroup()
		{
			Strings.Add("STRINGS.DUPLICANTS.CHOREGROUPS.SUITS.NAME", "Suits Wearer");
			Strings.Add("STRINGS.DUPLICANTS.CHOREGROUPS.MINDSET.NAME", ModStrings.SKILLGROUP.NAME);
			Strings.Add("STRINGS.DUPLICANTS.CHOREGROUPS.MINDSET.DESC", ModStrings.SKILLGROUP.DESC);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUMSKILL.SHORT_DESC", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUM.SHORT_DESC);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUMSKILL.SHORT_DESC_TOOLTIP", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUM.SHORT_DESC_TOOLTIP);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_JOYPEAKSSKILL.SHORT_DESC", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_JOYPEAKS.SHORT_DESC);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_JOYPEAKSSKILL.SHORT_DESC_TOOLTIP", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUM.SHORT_DESC_TOOLTIP);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_LONGREACHDIGGINGSKILL.SHORT_DESC", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_LONGREACHDIGGINGSKILL.SHORT_DESC);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_LONGREACHDIGGINGSKILL.SHORT_DESC_TOOLTIP", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_LONGREACHDIGGINGSKILL.SHORT_DESC_TOOLTIP);
Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_HAULING3.SHORT_DESC", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_HAULING3.SHORT_DESC);
			Strings.Add("STRINGS.DUPLICANTS.TRAITS.GRANTSKILL_HAULING3.SHORT_DESC_TOOLTIP", ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_HAULING3.SHORT_DESC_TOOLTIP);

			var choreGroups = Db.Get().ChoreGroups;
			if (!choreGroups.Exists("Mindset"))
			{
				choreGroups.Add(new ChoreGroup(
					"Mindset",
					ModStrings.SKILLGROUP.NAME,
					Db.Get().Attributes.Learning,
					"icon_errand_care",
					1,
					false));
			}
		}

		// Grupo novo para skills de comportamento/mentalidade.
		public static void AddCustomSkillGroup()
		{
			var groups = Db.Get().SkillGroups;
			if (!groups.Exists("Behavior"))
			{
				var group = groups.Add(new SkillGroup(
					"Behavior",
					"", // placeholder de string; veja nota abaixo
					ModStrings.SKILLGROUP.NAME,
					"icon_errand_care",
					"icon_archetype_care"));
				group.relevantAttributes = new List<Klei.AI.Attribute>
		{
			Db.Get().Attributes.Learning   // ← o [0] que o jogo lê no cartão
        };
				group.choreGroupID = "Mindset";
				group.requiredChoreGroups = new List<string> { "Behavior" };
				group.allowAsAptitude = true;
			}

			if (!groups.Exists("BionicBehavior"))
			{
				var group = groups.Add(new SkillGroup(
					"BionicBehavior",
					null, // placeholder de string; veja nota abaixo
					ModStrings.SKILLGROUP.NAME,
					"icon_errand_care",
					"icon_archetype_care"));
				group.relevantAttributes = new List<Klei.AI.Attribute>();
				//group.choreGroupID = "Mindset";
				group.requiredChoreGroups = new List<string>();
				group.allowAsAptitude = false;
			}
		}

		public static void AddCustomPerks()
		{
			SkillPerks skillPerks = Db.Get().SkillPerks;
			if (!skillPerks.Exists("LongReachDigging"))
			{
				Debug.Log("[NewSkills] Adding perk LongReachDigging...");
				skillPerks.Add(new SkillPerk("LongReachDigging", ModStrings.DUPLICANTS.PERKS.LONGREACHDIGGING.DESCRIPTION, null, null, null, false));
			}

			if (!skillPerks.Exists("OptimizedDigging"))
			{
				Debug.Log("[OptimizedDigging] Adding perk OptiomizedDigging...");
				skillPerks.Add(new SkillPerk("OptimizedDigging", ModStrings.DUPLICANTS.PERKS.OPTIMIZEDDIGGINGSKILL.DESCRIPTION, null, null, null, false));
			}
			
			if (!skillPerks.Exists("SuperOptimizedDigging"))
			{
				Debug.Log("[OptimizedDigging] Adding perk SuperOptimizedDigging...");
				skillPerks.Add(new SkillPerk("SuperOptimizedDigging", ModStrings.DUPLICANTS.PERKS.SUPEROPTIMIZEDDIGGINGSKILL.DESCRIPTION, null, null, null, false));
			}
			
			if (!skillPerks.Exists("UltraOptimizedDigging"))
			{
				Debug.Log("[OptimizedDigging] Adding perk UltraOptimizedDigging...");
				skillPerks.Add(new SkillPerk("UltraOptimizedDigging", ModStrings.DUPLICANTS.PERKS.ULTRAOPTIMIZEDDIGGINGSKILL.DESCRIPTION, null, null, null, false));
			}

			if (!skillPerks.Exists("IncreaseCarryAmountBig"))
			{
				Debug.Log("[NewSkills] Adding perk IncreaseCarryAmountBig...");
				skillPerks.Add(new SkillAttributePerk("IncreaseCarryAmountBig", Db.Get().Attributes.CarryAmount.Id, 1200f, ModStrings.DUPLICANTS.PERKS.INCREASECARRYAMOUNTBIG.NAME, false));
			}
			if (!skillPerks.Exists("IncreaseLearningSmall2"))
			{
				Debug.Log("[NewSkills] Adding perk IncreaseLearningSmall2...");
				skillPerks.Add(new SkillAttributePerk("IncreaseLearningSmall2", Db.Get().Attributes.Learning.Id, 2, ModStrings.DUPLICANTS.PERKS.INCREASELEARNINGSMALL2.NAME, false));
			}
			if (!skillPerks.Exists("IncreaseLearningMedium2"))
			{
				Debug.Log("[NewSkills] Adding perk IncreaseLearningMedium2...");
				skillPerks.Add(new SkillAttributePerk("IncreaseLearningMedium2", Db.Get().Attributes.Learning.Id, 2, ModStrings.DUPLICANTS.PERKS.INCREASELEARNINGMEDIUM2.NAME, false));
			}

			if (!skillPerks.Exists("NoSuitSwimPenalty"))
			{
				skillPerks.Add(new SkillPerk("NoSuitSwimPenalty",
					ModStrings.DUPLICANTS.PERKS.NOSUITSWIMPENALTY.DESCRIPTION, null, null, null, false));
			}

			if (!skillPerks.Exists("Styles"))
			{
				Debug.Log("[NewSkills] Adding perk Styles...");
			
				skillPerks.Add(new SkillAttributePerk("Styles",
					"Decor", +15,
					ModStrings.DUPLICANTS.PERKS.STYLES.NAME, false));
			}

			if (!skillPerks.Exists("Stimulus"))
			{
				Debug.Log("[NewSkills] Adding perk Stimulus...");
			
				skillPerks.Add(new SkillAttributePerk("Stimulus",
					Db.Get().Amounts.Stamina.deltaAttribute.Id, 0.0083333336f,
					ModStrings.DUPLICANTS.PERKS.STIMULUS.NAME, false));
			}

			if (!skillPerks.Exists("JoyPeaks"))
			{
				Debug.Log("[NewSkills] Adding perk JoyPeaks...");
				skillPerks.Add(new SkillPerk("JoyPeaks",
					ModStrings.DUPLICANTS.PERKS.JOYPEAKS.DESCRIPTION, null, null, null, false));
			}

			if (!skillPerks.Exists("StayCalm"))
			{
				Debug.Log("[NewSkills] Adding perk StayCalm...");
				// StressDelta: o jogo soma o valor deste atributo ao stress a cada ciclo
				// (escala 0-100, exibida como %). -5 = -5 pontos percentuais por ciclo.
				skillPerks.Add(new SkillAttributePerk("StayCalm",
					"StressDelta", -0.00833333f,
					ModStrings.DUPLICANTS.PERKS.STAYCALM.NAME, false));
			}

			if (!skillPerks.Exists("StayCalmBionic"))
			{
				Debug.Log("[NewSkills] Adding perk StayCalmBionic...");
				// StressDelta: o jogo soma o valor deste atributo ao stress a cada ciclo
				// (escala 0-100, exibida como %). -5 = -5 pontos percentuais por ciclo.
				skillPerks.Add(new SkillAttributePerk("StayCalmBionic",
					"StressDelta", -0.0166667f,
					ModStrings.DUPLICANTS.PERKS.STAYCALM.NAME, false));
			}

			if (!skillPerks.Exists("Oil"))
			{
				Debug.Log("[NewSkills] Adding perk Oil...");
				skillPerks.Add(new SkillAttributePerk("Oil",
					"BionicOilDelta", 0.00833337f,
					ModStrings.DUPLICANTS.PERKS.OIL.NAME, false));
			}

			// T1 — Pele Chumbada: reduz a % de radiação ABSORVIDA.
			if (!skillPerks.Exists("LeadSkin"))
			{
				skillPerks.Add(new SkillAttributePerk("LeadSkin",
					Db.Get().Attributes.RadiationResistance.Id,
					0.25f, // <<< VALOR DE TESTE — calibrar (ver nota de escala abaixo)
					ModStrings.DUPLICANTS.PERKS.LEADSKIN.NAME, false));
			}

			if (!skillPerks.Exists("RadMetabolism"))
			{
				skillPerks.Add(new SkillAttributePerk("RadMetabolism",
					Db.Get().Attributes.RadiationRecovery.Id,
					-0.20f, // <<< VALOR DE TESTE — calibrar contra TRAITS.RADIATION_EATER_RECOVERY
					ModStrings.DUPLICANTS.PERKS.RADMETABOLISM.NAME, false));
			}

		}

		public static void AddCustomTrais()
		{
			if (!Db.Get().traits.Exists("Mindless"))
			{
				Debug.Log("[NewSkills] Adding trait Mindless...");
				Db.Get().CreateTrait(
					"Mindless",
					ModStrings.DUPLICANTS.TRAITS.MINDLESS.NAME,
					ModStrings.DUPLICANTS.TRAITS.MINDLESS.DESC,
					null,   // parent de modifiers — padrão das fábricas vanilla
					true,   // shouldSave (persiste no save — TraitIds)
					new ChoreGroup[] { Db.Get().ChoreGroups.Get("Mindset") }, // já existe: AddCustomChoreGroup roda antes
					false,  // positiveTrait (as fábricas de trait negativo fixam false)
					true);  // isValidStarterTrait — pode nascer no trio inicial (como CantCook)
			}

			if (!Db.Get().traits.Exists("GrantSkill_NeutroniumSkill"))
			{
				Debug.Log("[NewSkills] Adding trait GrantSkill_NeutroniumSkill...");
				Klei.AI.TraitUtil.CreateSkillGrantingTrait(
					"GrantSkill_NeutroniumSkill",
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUM.NAME,
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_NEUTRONIUM.DESC,
					"NeutroniumSkill")();
			}

			if (!Db.Get().traits.Exists("GrantSkill_JoyPeaksSkill"))
			{
				Debug.Log("[NewSkills] Adding trait GrantSkill_JoyPeaksSkill...");
				Klei.AI.TraitUtil.CreateSkillGrantingTrait(
					"GrantSkill_JoyPeaksSkill",
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_JOYPEAKS.NAME,
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_JOYPEAKS.DESC,
					"JoyPeaksSkill")();
			}

			if (!Db.Get().traits.Exists("GrantSkill_LongReachDiggingSkill"))
			{
				Debug.Log("[NewSkills] Adding trait GrantSkill_JoyPeaksSkill...");
				Klei.AI.TraitUtil.CreateSkillGrantingTrait(
					"GrantSkill_LongReachDiggingSkill",
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_LONGREACHDIGGINGSKILL.NAME,
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_LONGREACHDIGGINGSKILL.DESC,
					"LongReachDiggingSkill")();
			}

			if (!Db.Get().traits.Exists("GrantSkill_Hauling3"))
			{
				Debug.Log("[NewSkills] Adding trait GrantSkill_Hauling3...");
				Klei.AI.TraitUtil.CreateSkillGrantingTrait(
					"GrantSkill_Hauling3",
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_HAULING3.NAME,
					ModStrings.DUPLICANTS.TRAITS.GRANTSKILL_HAULING3.DESC,
					"Hauling3")();
			}

			List<DUPLICANTSTATS.TraitVal> goodTraits = DUPLICANTSTATS.GOODTRAITS;
			DUPLICANTSTATS.TraitVal grantSkill_NeutroniumSkill = new DUPLICANTSTATS.TraitVal
			{
				id = "GrantSkill_NeutroniumSkill",
				statBonus = -DUPLICANTSTATS.LARGE_STATPOINT_BONUS,
				rarity = DUPLICANTSTATS.RARITY_LEGENDARY,
				mutuallyExclusiveTraits = new List<string> { "CantDig" },
				mutuallyExclusiveAptitudes = null,
				requiredDlcIds = null
			};
			goodTraits.Add(grantSkill_NeutroniumSkill);

			DUPLICANTSTATS.TraitVal grantSkill_JoyPeaksSkill = new DUPLICANTSTATS.TraitVal
			{
				id = "GrantSkill_JoyPeaksSkill",
				statBonus = -DUPLICANTSTATS.LARGE_STATPOINT_BONUS,
				rarity = DUPLICANTSTATS.RARITY_LEGENDARY,
				mutuallyExclusiveTraits = new List<string> { "Mindless" },
				mutuallyExclusiveAptitudes = null,
				requiredDlcIds = null
			};
			goodTraits.Add(grantSkill_JoyPeaksSkill);

			DUPLICANTSTATS.TraitVal grantSkill_LongReachDiggingSkill = new DUPLICANTSTATS.TraitVal
			{
				id = "GrantSkill_LongReachDiggingSkill",
				statBonus = -DUPLICANTSTATS.LARGE_STATPOINT_BONUS,
				rarity = DUPLICANTSTATS.RARITY_LEGENDARY,
				mutuallyExclusiveTraits = new List<string> { "CantDig" },
				mutuallyExclusiveAptitudes = null,
				requiredDlcIds = null
			};
			goodTraits.Add(grantSkill_LongReachDiggingSkill);

			DUPLICANTSTATS.TraitVal grantSkill_Hauling3 = new DUPLICANTSTATS.TraitVal
			{
				id = "GrantSkill_Hauling3",
				statBonus = -DUPLICANTSTATS.LARGE_STATPOINT_BONUS,
				rarity = DUPLICANTSTATS.RARITY_LEGENDARY,
				mutuallyExclusiveTraits = null,
				mutuallyExclusiveAptitudes = null,
				requiredDlcIds = null
			};
			goodTraits.Add(grantSkill_Hauling3);



			List<DUPLICANTSTATS.TraitVal> badTraits = DUPLICANTSTATS.BADTRAITS;
			DUPLICANTSTATS.TraitVal item = new DUPLICANTSTATS.TraitVal
			{
				id = "Mindless",
				rarity = DUPLICANTSTATS.RARITY_COMMON,
				mutuallyExclusiveTraits = null,
				mutuallyExclusiveAptitudes = new List<HashedString> { "Behavior" },
				requiredDlcIds = null
			};
			badTraits.Add(item);
		}

		public static void AddCustomSkills()
		{
			Skills skills = Db.Get().Skills;
			Skill mining = skills.Mining1;
			Skill mining2 = skills.Mining2;
			Skill mining3 = skills.Mining3;
			Skill carry2 = skills.Hauling2;

			
			if (!skills.Exists("OptimizedDiggingSkill"))
			{
				Debug.Log("[NewSkills] Adding skill OptimizedDiggingSkill...");
				Skill resource = new Skill("OptimizedDiggingSkill", ModStrings.DUPLICANTS.SKILLS.OPTIMIZEDDIGGINGSKILL.NAME, ModStrings.DUPLICANTS.SKILLS.OPTIMIZEDDIGGINGSKILL.DESCRIPTION, 0, "", "skillbadge_digging1", Db.Get().SkillGroups.Mining.Id, new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("OptimizedDigging")
				},
				new List<string> (), 
				"Minion", null, null);
				skills.Add(resource);
			}
			
			if (!skills.Exists("SuperOptimizedDiggingSkill"))
			{
				Debug.Log("[NewSkills] Adding skill SuperOptimizedDiggingSkill...");
				Skill resource2 = new Skill("SuperOptimizedDiggingSkill", ModStrings.DUPLICANTS.SKILLS.SUPEROPTIMIZEDDIGGINGSKILL.NAME, ModStrings.DUPLICANTS.SKILLS.SUPEROPTIMIZEDDIGGINGSKILL.DESCRIPTION, 1, "", "skillbadge_digging2", Db.Get().SkillGroups.Mining.Id, new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("SuperOptimizedDigging")
				}, new List<string>
				{
					mining.Id, skills.Get("OptimizedDiggingSkill").Id
					
				}, "Minion", null, null);
				skills.Add(resource2);
			}
			
			if (!skills.Exists("UltraOptimizedDiggingSkill"))
			{
				Debug.Log("[NewSkills] Adding skill UltraOptimizedDiggingSkill...");
				Skill resource3 = new Skill(
					"UltraOptimizedDiggingSkill", 
					ModStrings.DUPLICANTS.SKILLS.ULTRAOPTIMIZEDDIGGINGSKILL.NAME, 
					ModStrings.DUPLICANTS.SKILLS.ULTRAOPTIMIZEDDIGGINGSKILL.DESCRIPTION, 
					2, 
					"", "skillbadge_digging3", 
					Db.Get().SkillGroups.Mining.Id, 
					new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("UltraOptimizedDigging")
				}, 
				new List<string>
				{
					mining2.Id, skills.Get("SuperOptimizedDiggingSkill").Id
					
				}, 
				"Minion", null, null);
				skills.Add(resource3);
			}

			if (!skills.Exists("LongReachDiggingSkill"))
			{
				Debug.Log("[LongReachSkill] Adding skill LongReachDiggingSkill...");
				Skill resource = new Skill("LongReachDiggingSkill", ModStrings.DUPLICANTS.SKILLS.LONGREACHDIGGING.NAME, ModStrings.DUPLICANTS.SKILLS.LONGREACHDIGGING.DESCRIPTION, 1, "", "skillbadge_LongReachSkill1", Db.Get().SkillGroups.Mining.Id, new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("LongReachDigging")
				}, new List<string>
				{
					mining.Id, skills.Building1.Id
				}, "Minion", null, null);
				skills.Add(resource);
			}

			if (!skills.Exists("Hauling3"))
			{
				Debug.Log("[NewSkills] Adding skill Hauling3...");
				Skill resource = new Skill("Hauling3", ModStrings.DUPLICANTS.SKILLS.HAULING3.NAME, ModStrings.DUPLICANTS.SKILLS.HAULING3.DESCRIPTION, 2, "hat_role_hauling3", "skillbadge_role_hauling3", Db.Get().SkillGroups.Hauling.Id, new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("IncreaseCarryAmountBig")
				}, new List<string>
				{
					carry2.Id,
				}, "Minion", null, null);
				skills.Add(resource);
			}

			if (DlcManager.IsContentSubscribed("DLC5_ID") && !skills.Exists("NoSuitSwimPenaltySkill"))
			{
				Debug.Log("[NewSkills] Adding skill NoSuitSwimPenaltySkill...");
				Skill resource = new Skill(
					"NoSuitSwimPenaltySkill",
					ModStrings.DUPLICANTS.SKILLS.NOSUITSWIMPENALTY.NAME,
					ModStrings.DUPLICANTS.SKILLS.NOSUITSWIMPENALTY.DESCRIPTION,
					1,
					"",
					"skillbadge_NoSuitSwimPenalty",
					Db.Get().SkillGroups.Suits.Id,   // ← grupo da natação (nossa reordenação a coloca junto dos trajes)
					new List<SkillPerk> { Db.Get().SkillPerks.Get("NoSuitSwimPenalty") },
					new List<string> { skills.Swimming1.Id, skills.ThermalSuits.Id },  // natação 2 + traje 1
					"Minion", null, null);
				skills.Add(resource);
			}

			// Tier 0 — Estimulus (sem pré-requisitos)
			if (!skills.Exists("StimulusSkill"))
			{
				Skill resource = new Skill(
					"StimulusSkill",
					ModStrings.DUPLICANTS.SKILLS.STIMULUS.NAME,
					ModStrings.DUPLICANTS.SKILLS.STIMULUS.DESCRIPTION,
					0, // tier 0 = coluna 1
					"hat_stymulus", "skillbadge_stimulus",
					Db.Get().SkillGroups.Get("Behavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("Stimulus") },
					new List<string> (),
					"Minion", null, null);
				skills.Add(resource);
			}

			// Tier 1 — Picos de Alegria (Muito Estiloso)
			if (!skills.Exists("JoyPeaksSkill"))
			{
				Skill resource = new Skill(
					"JoyPeaksSkill",
					ModStrings.DUPLICANTS.SKILLS.JOYPEAKS.NAME,
					ModStrings.DUPLICANTS.SKILLS.JOYPEAKS.DESCRIPTION,
					1, 
					"", "skillbadge_JoyPeaks",
					Db.Get().SkillGroups.Get("Behavior").Id,
					new List<SkillPerk> {
						Db.Get().SkillPerks.Get("IncreaseLearningSmall2"), Db.Get().SkillPerks.Get("JoyPeaks") },
					new List<string> { skills.Get("StimulusSkill").Id },
					"Minion", null, null);
				skills.Add(resource);
			}

			// Tier 2 — Fique Calmo (pré-requisito: Picos de Alegria)
			if (!skills.Exists("StayCalmSkill"))
			{
				Skill resource = new Skill(
					"StayCalmSkill",
					ModStrings.DUPLICANTS.SKILLS.STAYCALM.NAME,
					ModStrings.DUPLICANTS.SKILLS.STAYCALM.DESCRIPTION,
					2, // tier 2 = coluna 1
					"", "skillbadge_stay_calm",
					Db.Get().SkillGroups.Get("Behavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("IncreaseLearningMedium2"), Db.Get().SkillPerks.Get("StayCalm") },
					new List<string> { skills.Get("JoyPeaksSkill").Id },
					"Minion", null, null);
				skills.Add(resource);
			}

			// Tier 0 — Muito Estiloso (sem pré-requisitos)
			if (!skills.Exists("StylishSkill"))
			{
				Skill resource = new Skill(
					"StylishSkill",
					ModStrings.DUPLICANTS.SKILLS.STYLES.NAME,
					ModStrings.DUPLICANTS.SKILLS.STYLES.DESCRIPTION,
					0, // tier 0 = coluna 1
					"", "skillbadge_style",
					Db.Get().SkillGroups.Get("Behavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("Styles") },
					new List<string> (),
					"Minion", null, null);
				skills.Add(resource);
			}

			if (!skills.Exists("NeutroniumSkill"))
			{
				skills.Add(new Skill("NeutroniumSkill",
					ModStrings.DUPLICANTS.SKILLS.NEUTRONIUM.NAME,
					ModStrings.DUPLICANTS.SKILLS.NEUTRONIUM.DESCRIPTION,
					3, "", "skillbadge_role_mining4",   // badge provisório
					Db.Get().SkillGroups.Mining.Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("CanDigUnobtanium") },
					new List<string> { skills.Mining3.Id },
					"Minion", null, null));
			}


			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("StimulusBionicSkill"))
			{
				skills.Add(new Skill(
					"StimulusBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.STIMULUS.NAME,
					ModStrings.DUPLICANTS.SKILLS.STIMULUS.DESCRIPTION,
					0, // tier 0 = coluna 1
					"hat_stymulus", "skillbadge_stimulus",
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("Oil") },
					new List<string> (),
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("JoyPeaksBionicSkill"))
			{
				skills.Add(new Skill(
					"JoyPeaksBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.JOYPEAKS.NAME,
					ModStrings.DUPLICANTS.SKILLS.JOYPEAKS.DESCRIPTION,
					1, // tier 1 = coluna 0 (vanilla usa tier 0-indexed — confirme no dnSpy)
					"", "skillbadge_JoyPeaks",
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> {
					Db.Get().SkillPerks.Get("JoyPeaks") },
					new List<string> { skills.Get("StimulusBionicSkill").Id },
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3, null));
			}

			// Tier 2 — Fique Calmo (pré-requisito: Picos de Alegria)
			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("StayCalmSBionicSkill"))
			{
				skills.Add(new Skill(
					"StayCalmBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.STAYCALM.NAME,
					ModStrings.DUPLICANTS.SKILLS.STAYCALM.DESCRIPTION,
					2, // tier 2 = coluna 1
					"", "skillbadge_stay_calm",
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("StayCalmBionic") },
					new List<string> { skills.Get("JoyPeaksBionicSkill").Id },
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3, null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("OptimizedDiggingBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill OptimizedDiggingBionicSkill...");
				skills.Add(new Skill("OptimizedDiggingBionicSkill", ModStrings.DUPLICANTS.SKILLS.OPTIMIZEDDIGGINGSKILL.NAME, ModStrings.DUPLICANTS.SKILLS.OPTIMIZEDDIGGINGSKILL.DESCRIPTION, 0, "", "skillbadge_digging1", Db.Get().SkillGroups.Get("BionicBehavior").Id, new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("OptimizedDigging")
				},
				new List<string> (), 
				GameTags.Minions.Models.Bionic.Name,
				DlcManager.DLC3, null));
				//skills.Add(resource);
			}
			
			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("SuperOptimizedDiggingBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill SuperOptimizedDiggingBionicSkill...");
				skills.Add(new Skill("SuperOptimizedDiggingBionicSkill", ModStrings.DUPLICANTS.SKILLS.SUPEROPTIMIZEDDIGGINGSKILL.NAME, ModStrings.DUPLICANTS.SKILLS.SUPEROPTIMIZEDDIGGINGSKILL.DESCRIPTION, 1, "", "skillbadge_digging2", Db.Get().SkillGroups.Get("BionicBehavior").Id, new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("SuperOptimizedDigging")
				}, new List<string>
				{
					skills.Get("OptimizedDiggingBionicSkill").Id
					
				}, 
				GameTags.Minions.Models.Bionic.Name,
				DlcManager.DLC3, null));
				//skills.Add(resource2);
			}
			
			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("UltraOptimizedDiggingBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill UltraOptimizedDiggingBionicSkill...");
				skills.Add(new Skill(
					"UltraOptimizedDiggingBionicSkill", 
					ModStrings.DUPLICANTS.SKILLS.ULTRAOPTIMIZEDDIGGINGSKILL.NAME, 
					ModStrings.DUPLICANTS.SKILLS.ULTRAOPTIMIZEDDIGGINGSKILL.DESCRIPTION, 
					2, 
					"", "skillbadge_digging3", 
					Db.Get().SkillGroups.Get("BionicBehavior").Id, 
					new List<SkillPerk>
				{
					Db.Get().SkillPerks.Get("UltraOptimizedDigging")
				}, 
				new List<string>
				{
					skills.Get("SuperOptimizedDiggingBionicSkill").Id
					
				}, 
				GameTags.Minions.Models.Bionic.Name,
				DlcManager.DLC3, null));
				//skills.Add(resource3);
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") &&!skills.Exists("StylishBionicSkill"))
			{
				skills.Add(new Skill(
					"StylishBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.STYLES.NAME,
					ModStrings.DUPLICANTS.SKILLS.STYLES.DESCRIPTION,
					0, // tier 0 = coluna 1
					"", "skillbadge_style",
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("Styles") },
					new List<string>(),
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && DlcManager.IsExpansion1Active() && !skills.Exists("LeadSkinBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill LeadSkinBionicSkill...");
				skills.Add(new Skill(
					"LeadSkinBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.LEADSKINBIONICSKILL.NAME,
					ModStrings.DUPLICANTS.SKILLS.LEADSKINBIONICSKILL.DESCRIPTION,
					1,
					"",
					"skillbadge_lead_skin",         // reusa o badge da skill normal
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("LeadSkin") },
					new List<string>(),
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && DlcManager.IsExpansion1Active() && !skills.Exists("RadMetabolismBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill RadMetabolismBionicSkill...");
				skills.Add(new Skill(
					"RadMetabolismBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.RADMETABOLISMBIONICSKILL.NAME,
					ModStrings.DUPLICANTS.SKILLS.RADMETABOLISMBIONICSKILL.DESCRIPTION,
					2,
					"",
					"skillbadge_atomic_metabolism",
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("RadMetabolism") },
					new List<string> { skills.Get("LeadSkinBionicSkill").Id },
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("LongReachDiggingBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill LongReachDiggingBionicSkill...");
				skills.Add(new Skill(
					"LongReachDiggingBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.LONGREACHDIGGINGBIONIC.NAME,
					ModStrings.DUPLICANTS.SKILLS.LONGREACHDIGGINGBIONIC.DESCRIPTION,
					1,
					"",
					"skillbadge_LongReachSkill1",
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("LongReachDigging") },
					new List<string>(),
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("NeutroniumBionicSkill"))
			{
				skills.Add(new Skill("NeutroniumBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.NEUTRONIUM.NAME,
					ModStrings.DUPLICANTS.SKILLS.NEUTRONIUM.DESCRIPTION,
					2, "", "skillbadge_role_mining3",   // badge provisório
					Db.Get().SkillGroups.Get("BionicBehavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("CanDigUnobtanium") },
					new List<string> { skills.Get("LongReachDiggingBionicSkill").Id },
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}

			if (DlcManager.IsContentSubscribed("DLC3_ID") && !skills.Exists("NoSuitSwimPenaltyBionicSkill"))
			{
				Debug.Log("[NewSkills] Adding skill NoSuitSwimPenaltyBionicSkill...");
				skills.Add(new Skill(
					"NoSuitSwimPenaltyBionicSkill",
					ModStrings.DUPLICANTS.SKILLS.NOSUITSWIMPENALTY.NAME,
					ModStrings.DUPLICANTS.SKILLS.NOSUITSWIMPENALTY.DESCRIPTION,
					1,
					"",
					"skillbadge_NoSuitSwimPenalty",
					Db.Get().SkillGroups.Get("BionicBehavior").Id, 
					new List<SkillPerk> { Db.Get().SkillPerks.Get("NoSuitSwimPenalty") },
					new List<string>(), 
					GameTags.Minions.Models.Bionic.Name,
					DlcManager.DLC3,
					null));
			}




			if (DlcManager.IsExpansion1Active() && !skills.Exists("LeadSkinSkill"))
			{
				skills.Add(new Skill("LeadSkinSkill",
					ModStrings.DUPLICANTS.SKILLS.LEADSKIN.NAME,
					ModStrings.DUPLICANTS.SKILLS.LEADSKIN.DESCRIPTION,
					1, "", "skillbadge_lead_skin",
					Db.Get().SkillGroups.Get("Behavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("LeadSkin") },
					new List<string>(), "Minion", DlcManager.EXPANSION1, null));
			}

			if (DlcManager.IsExpansion1Active() && !skills.Exists("RadMetabolismSkill"))
			{
				skills.Add(new Skill("RadMetabolismSkill",
					ModStrings.DUPLICANTS.SKILLS.RADMETABOLISM.NAME,
					ModStrings.DUPLICANTS.SKILLS.RADMETABOLISM.DESCRIPTION,
					2, "", "skillbadge_atomic_metabolism",
					Db.Get().SkillGroups.Get("Behavior").Id,
					new List<SkillPerk> { Db.Get().SkillPerks.Get("RadMetabolism") },
					new List<string> { skills.Get("LeadSkinSkill").Id },
					"Minion", DlcManager.EXPANSION1, null));
			}

		}

		// Reordena os grupos de skills na tela de habilidades.

		public static void ReorderSkillGroups()
		{
			var groups = Db.Get().SkillGroups.resources;
			if (groups == null || groups.Count < 2)
				return;

			// <<< EDITE AQUI: ordem desejada, de cima para baixo na tela >>>
			string[] desiredOrder = new string[]
			{
		"Mining",
		"Building",
		"Technicals",
		"Research",
		"Rocketry",
		"Suits",
		"SwimmingSkills",
		"Hauling",
		"Basekeeping",
		"Behavior",
		"Cooking",
		"Farming",
		"Ranching",
		"Art",
		"MedicalAid"
			};

			var position = new Dictionary<string, int>();
			for (int i = 0; i < desiredOrder.Length; i++)
				position[desiredOrder[i]] = i;

			// Estável: separa conhecidos (ordenados) e desconhecidos (mantêm ordem original no final).
			var known = new List<SkillGroup>();
			var unknown = new List<SkillGroup>();
			foreach (var g in groups)
			{
				if (position.ContainsKey(g.Id))
					known.Add(g);
				else
					unknown.Add(g);
			}
			known.Sort((a, b) => position[a.Id].CompareTo(position[b.Id]));

			groups.Clear();
			groups.AddRange(known);
			groups.AddRange(unknown);

			//Debug.Log("[NewSkills] SkillGroups reordenados: " + string.Join(", ", groups.ConvertAll(g => g.Id)));
		}

		private static bool patched;
	}
}
