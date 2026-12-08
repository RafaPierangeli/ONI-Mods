using System;
using System.Collections.Generic;
using KSerialization;
using UnityEngine;
using STRINGS;
using Klei.AI;

namespace ArtifactCabinet
{
	[SerializationConfig(MemberSerialization.OptIn)]
	public class ArtifactCabinet : KMonoBehaviour, IUserControlledCapacity
	{
		private const float MINIMUM_DECOR_PER_ITEM = 5f;
		private const float STORED_DECOR_MODIFIER = 0.5f;

		// Persistido no save. Infinito = usa a capacidade cheia do Storage (2500 kg).
		[Serialize]
		private float userMaxCapacity = float.PositiveInfinity;

		[MyCmpGet] public Storage storage;
		[MyCmpGet] public TreeFilterable filterable;
		[MyCmpGet] public DecorProvider decorProvider;

		protected FilteredStorage filteredStorage;

		private KBatchedAnimController anim;
		private int storageChangeHandle = -1;
		private int copySettingsHandle = -1;

		public string choreTypeID = Db.Get().ChoreTypes.StorageFetch.Id;

		private readonly Dictionary<Tag, AttributeModifier> decorModifiers =
			new Dictionary<Tag, AttributeModifier>();

		private static readonly Action<object, object> OnStorageChangeDelegate =
			delegate(object cmp, object data)
			{
				((ArtifactCabinet)cmp).OnStorageChanged();
			};

		private static readonly Action<object, object> OnCopySettingsDelegate =
			delegate(object cmp, object data)
			{
				((ArtifactCabinet)cmp).OnCopySettings(data);
			};

		protected override void OnPrefabInit()
		{
			base.OnPrefabInit();

			// (root, forbidden_tags, capacity_control, use_logic_meter, fetch_chore_type)
			// capacity_control = this: agora o FilteredStorage respeita o slider.
			this.filteredStorage = new FilteredStorage(
				this,
				null,
				this,
				false,
				Db.Get().ChoreTypes.Get(this.choreTypeID));
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();

			this.anim = this.GetComponent<KBatchedAnimController>();

			this.storageChangeHandle = this.Subscribe(
				-1697596308 /* OnStorageChange */, OnStorageChangeDelegate, this);

			this.copySettingsHandle = this.Subscribe(
				-905833192 /* OnCopySettings */, OnCopySettingsDelegate, this);

			this.filteredStorage.FilterChanged();
			this.OnStorageChanged();
		}

		protected override void OnCleanUp()
		{
			if (this.storageChangeHandle != -1)
				this.Unsubscribe(ref this.storageChangeHandle);

			if (this.copySettingsHandle != -1)
				this.Unsubscribe(ref this.copySettingsHandle);

			if (this.filteredStorage != null)
				this.filteredStorage.CleanUp();

			base.OnCleanUp();
		}

		// ---------- IUserControlledCapacity ----------

		public bool ControlEnabled()
		{
			return true;
		}

		public float UserMaxCapacity
		{
			get
			{
				// nunca deixa o slider prometer mais do que o Storage tem
				return Mathf.Min(this.userMaxCapacity, this.storage.capacityKg);
			}
			set
			{
				this.userMaxCapacity = value;
				// sem isto, o FetchList continua dimensionado pela capacidade antiga
				this.filteredStorage.FilterChanged();
			}
		}

		public float AmountStored
		{
			get { return this.storage.MassStored(); }
		}

		public float MinCapacity
		{
			get { return 0f; }
		}

		public float MaxCapacity
		{
			get { return this.storage.capacityKg; }
		}

		public bool WholeValues
		{
			get { return false; }
		}

		public LocString CapacityUnits
		{
			get { return GameUtil.GetCurrentMassUnit(false); }
		}

		// ---------- copiar configuracoes ----------

		private void OnCopySettings(object data)
		{
			GameObject go = data as GameObject;
			if (go == null)
				return;

			ArtifactCabinet other = go.GetComponent<ArtifactCabinet>();
			if (other == null)
				return;

			// o filtro e copiado pelo TreeFilterable; aqui so a capacidade
			this.UserMaxCapacity = other.UserMaxCapacity;
		}

		// ---------- animacao e decor ----------

		private void OnStorageChanged()
		{
			this.RefreshSymbols();
			this.RefreshDecor();
		}

		private void RefreshSymbols()
		{
			if (this.anim == null) return;

			for (int i = 0; i < Artifacts.AllSymbols.Length; i++)
				this.SetSymbol(Artifacts.AllSymbols[i], false);

			if (this.storage == null) return;

			List<GameObject> items = this.storage.items;
			for (int i = 0; i < items.Count; i++)
			{
				GameObject item = items[i];
				if (item == null) continue;

				KPrefabID prefabId = item.GetComponent<KPrefabID>();
				if (prefabId == null || !Artifacts.IsArtifact(prefabId.PrefabTag))
					continue;

				string symbol = Artifacts.SymbolFor(prefabId.PrefabTag);
				if (symbol != null)
					this.SetSymbol(symbol, true);
			}
		}

		private void SetSymbol(string symbol, bool visible)
		{
			try { this.anim.SetSymbolVisiblity(symbol, visible); }
			catch (Exception) { }
		}

		private void RefreshDecor()
		{
			if (this.decorProvider == null || this.storage == null) return;

			Attributes attributes = this.GetAttributes();

			foreach (AttributeModifier mod in this.decorModifiers.Values)
				attributes.Remove(mod);
			this.decorModifiers.Clear();

			List<GameObject> items = this.storage.items;
			for (int i = 0; i < items.Count; i++)
			{
				GameObject item = items[i];
				if (item == null || item.GetComponent<DecorProvider>() == null)
					continue;

				KPrefabID prefabId = item.GetComponent<KPrefabID>();
				if (prefabId == null) continue;

				PrimaryElement pe = item.GetComponent<PrimaryElement>();
				float units = pe != null ? pe.Units : 1f;

				float itemDecor = Db.Get().BuildingAttributes.Decor
					.Lookup(item).GetTotalValue();

				float value = units * Mathf.Max(
					itemDecor * STORED_DECOR_MODIFIER, MINIMUM_DECOR_PER_ITEM);

				Tag prefabTag = prefabId.PrefabTag;
				string desc = string.Format(
					BUILDINGS.PREFABS.ITEMPEDESTAL.DISPLAYED_ITEM_FMT,
					prefabTag.ProperName());

				if (this.decorModifiers.TryGetValue(prefabTag, out AttributeModifier existing))
					existing.SetValue(existing.Value + value);
				else
					this.decorModifiers[prefabTag] = new AttributeModifier(
						Db.Get().BuildingAttributes.Decor.Id, value, desc, false, false, true);
			}

			foreach (AttributeModifier mod in this.decorModifiers.Values)
				attributes.Add(mod);
		}
	}
}