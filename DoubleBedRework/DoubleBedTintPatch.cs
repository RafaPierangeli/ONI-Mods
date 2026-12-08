using HarmonyLib;
using UnityEngine;

namespace DoubleBed
{
	internal static class BunkTint
	{
		private const string TAG = "[DoubleBed][tint] ";

		// Cama de baixo a partir de qualquer objeto da beliche.
		// Ignora objetos com DoubleBedUpperMarker (o locator).
		public static global::DoubleBed.DoubleBed FindLowerBed(GameObject from)
		{
			if (from == null)
			{
				return null;
			}

			if (from.GetComponent<DoubleBedUpperMarker>() == null)
			{
				global::DoubleBed.DoubleBed direct = from.GetComponent<global::DoubleBed.DoubleBed>();
				if (direct != null)
				{
					return direct;
				}
			}

			int cell = Grid.PosToCell(from);
			for (int level = 1; level <= 2; level++)
			{
				int below = Grid.OffsetCell(cell, 0, -level);
				if (!Grid.IsValidCell(below))
				{
					continue;
				}
				GameObject go = Grid.Objects[below, 1];
				if (go == null || go.GetComponent<DoubleBedUpperMarker>() != null)
				{
					continue;
				}
				global::DoubleBed.DoubleBed bed = go.GetComponent<global::DoubleBed.DoubleBed>();
				if (bed != null)
				{
					return bed;
				}
			}
			return null;
		}

		// Pinta a cama de baixo como "atribuida" se qualquer andar tiver dono.
		public static void Sync(GameObject from)
		{
			global::DoubleBed.DoubleBed bed = FindLowerBed(from);
			if (bed == null)
			{
				return;
			}

			Ownable lower = bed.GetComponent<Ownable>();
			if (lower == null)
			{
				return;
			}

			int upperCell = Grid.OffsetCell(Grid.PosToCell(bed), 0, 1);
			DoubleBedUpperMarker marker = DoubleBedUpperMarker.Find(upperCell);
			Ownable upper = (marker != null) ? marker.GetComponent<Ownable>() : null;

			bool assigned = (lower.assignee != null) || (upper != null && upper.assignee != null);

			KAnimControllerBase anim = bed.GetComponent<KAnimControllerBase>();
			if (anim == null || !anim.HasBatchInstanceData)
			{
				return;
			}

			Color unowned = Traverse.Create(lower).Field("unownedTint").GetValue<Color>();
			Color owned = Traverse.Create(lower).Field("ownedTint").GetValue<Color>();

			anim.TintColour = assigned ? owned : unowned;

			Debug.Log(BunkTint.TAG + "cama=" + bed.gameObject.name +
				" baixo=" + (lower.assignee != null) +
				" cima=" + (upper != null && upper.assignee != null) +
				" -> " + (assigned ? "BRANCA" : "CINZA"));
		}
	}

	// UpdateTint e privado, mas o Harmony alcanca. Roda depois do original,
	// entao a nossa decisao vale. Chamado tanto ao atribuir quanto ao carregar o save.
	[HarmonyPatch(typeof(Ownable), "UpdateTint")]
	internal static class OwnableTintPatch
	{
		private static void Postfix(Ownable __instance)
		{
			BunkTint.Sync(__instance.gameObject);
		}
	}
}