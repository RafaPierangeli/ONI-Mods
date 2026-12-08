using HarmonyLib;
using UnityEngine.Pool;

namespace NewSkills
{
    
    [HarmonyPatch(typeof(BipedTransitionLayer), "BeginTransition")]
    internal static class SwimSpeedPatch
    {
        private static void Prefix(
            Navigator navigator, Navigator.ActiveTransition transition,
            bool ___isWalking, out bool __state)
        {
            __state = false; // default: penalidade vanilla permanece

            if (!PerkState.HasPerk(navigator, "NoSuitSwimPenalty"))
                return;

            bool hasOnlyAtmoSuit = SuitFlags.HasOnlyAtmoSuit(navigator.flags);
            bool isSwim = transition.start == NavType.Swim || transition.end == NavType.Swim;
            bool isTube = transition.start == NavType.Tube || transition.end == NavType.Tube;
            bool isHover = transition.start == NavType.Hover || transition.end == NavType.Hover;
            bool isPoleDown = (transition.start == NavType.Pole || transition.end == NavType.Pole)
                && transition.y < 0 && transition.x == 0;
            bool isWalking = ___isWalking && !isPoleDown && !isTube && !isHover;

            __state = hasOnlyAtmoSuit && isSwim && !isTube && !isHover && !isWalking;
        }

        private static void Postfix(Navigator.ActiveTransition transition, bool __state)
        {
            if (__state)
                transition.speed /= 0.3f;
        }
    }

    [HarmonyPatch(typeof(MinionPathFinderAbilities), "GetSubmergedPathCostPenalty")]
    internal static class PathCostPatch
    {
        private static readonly System.Reflection.FieldInfo navigatorField =
    AccessTools.Field(typeof(PathFinderAbilities), "navigator");
        
        private static bool Prefix(
            MinionPathFinderAbilities __instance,
            PathFinder.PotentialPath path, NavGrid.Link link, ref int __result)
        {
            var navigator = (Navigator)navigatorField.GetValue(__instance);
            if (navigator == null || !PerkState.HasPerk(navigator, "NoSuitSwimPenalty"))
                return true;

            if (link.endNavType != NavType.Swim || !SuitFlags.HasOnlyAtmoSuit(path.flags))
                return true;

            __result = 0;
            return false;
        }
    }

    // Suprime o status item da penalidade só para quem tem o perk.
    [HarmonyPatch(typeof(KSelectable), "ToggleStatusItem",
        new[] { typeof(StatusItem), typeof(bool), typeof(object) })]
    internal static class SuitSwimPenaltyStatusPatch
    {
        private static void Prefix(KSelectable __instance, StatusItem status_item, ref bool on)
        {
            if (!on || status_item == null || status_item.Id != "HasSuitSwimPenalty")
                return;

            var navigator = __instance.GetComponent<Navigator>();
            if (navigator != null
                && PerkState.HasPerk(navigator, "NoSuitSwimPenalty")
                && SuitFlags.HasOnlyAtmoSuit(navigator.flags))
            {
                on = false;
            }
        }
    }

    internal static class SuitFlags
	{
		internal static bool HasOnlyAtmoSuit(PathFinder.PotentialPath.Flags flags)
		{
			bool flag = (flags & PathFinder.PotentialPath.Flags.HasAtmoSuit) > PathFinder.PotentialPath.Flags.None;
			bool flag2 = (flags & (PathFinder.PotentialPath.Flags.HasJetPack | PathFinder.PotentialPath.Flags.HasLeadSuit)) > PathFinder.PotentialPath.Flags.None;
			return flag && !flag2;
		}
	}
}