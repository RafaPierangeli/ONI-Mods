using System.Collections.Generic;
using UnityEngine;

namespace DoubleBed
{
	[SkipSaveFileSerialization]
	internal class DoubleBedUpperMarker : KMonoBehaviour, IGameObjectEffectDescriptor
	{
		private static readonly Dictionary<int, DoubleBedUpperMarker> registry = new Dictionary<int, DoubleBedUpperMarker>();

		private int cell = -1;

		public static DoubleBedUpperMarker Find(int cell)
		{
			DoubleBedUpperMarker marker;
			if (DoubleBedUpperMarker.registry.TryGetValue(cell, out marker) && marker != null)
			{
				return marker;
			}
			return null;
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.cell = Grid.PosToCell(this);

			DoubleBedUpperMarker existing = DoubleBedUpperMarker.Find(this.cell);
			if (existing != null && existing != this)
			{
				// Mantem o que tem duplicante atribuido. Em empate, mantem o existente.
				if (this.IsAssigned() && !existing.IsAssigned())
				{
					Debug.Log("[DoubleBed][DIAG] upper duplicado substituido cell=" + this.cell);
					Util.KDestroyGameObject(existing.gameObject);
				}
				else
				{
					Debug.Log("[DoubleBed][DIAG] upper duplicado descartado cell=" + this.cell);
					Util.KDestroyGameObject(this.gameObject);
					return;
				}
			}

			DoubleBedUpperMarker.registry[this.cell] = this;
			Debug.Log("[DoubleBed][DIAG] upper locator ativo cell=" + this.cell + " assigned=" + this.IsAssigned());

			DoubleBed bed = DoubleBedUpperMarker.FindBed(this.cell);
			if (bed != null)
			{
				bed.RegisterUpper(this.GetComponent<Sleepable>());
			}
		}

		protected override void OnCleanUp()
		{
			if (this.cell != -1 && DoubleBedUpperMarker.registry.ContainsKey(this.cell) && DoubleBedUpperMarker.registry[this.cell] == this)
			{
				DoubleBedUpperMarker.registry.Remove(this.cell);
			}

			DoubleBed bed = DoubleBedUpperMarker.FindBed(this.cell);
			if (bed != null)
			{
				bed.UnregisterUpper(this.GetComponent<Sleepable>());
			}
			base.OnCleanUp();
		}

		// Os efeitos da cama de baixo tambem aparecem no locator, sem patch.
		public void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
		{
			DoubleBed bed = DoubleBedUpperMarker.FindBed(Grid.PosToCell(this));
			if (bed != null)
			{
				bed.CollectDescriptors(go, descriptors);
			}
		}

		private bool IsAssigned()
		{
			Ownable ownable = this.GetComponent<Ownable>();
			return ownable != null && ownable.IsAssigned();
		}

		// Recebe a célula do locator (andar de cima) e procura a cama de baixo logo abaixo.
		private static DoubleBed FindBed(int upperCell)
		{
			if (upperCell == -1)
			{
				return null;
			}
			int lowerCell = Grid.OffsetCell(upperCell, 0, -1);
			foreach (IBasicBuilding item in Components.BasicBuildings.Items)
			{
				DoubleBed bed = item as DoubleBed;
				if (bed != null && Grid.PosToCell(bed) == lowerCell)
				{
					return bed;
				}
			}
			return null;
		}
	}
}