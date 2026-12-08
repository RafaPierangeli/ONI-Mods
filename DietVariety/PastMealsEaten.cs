using System;
using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace DietVariety
{
	[SerializationConfig(MemberSerialization.OptIn)]
	internal class PastMealsEaten : KMonoBehaviour
	{

		public static PastMealsEaten Instance
		{
			get
			{
				if (PastMealsEaten._instance == null)
				{
					PastMealsEaten._instance = SaveGame.Instance.GetComponent<PastMealsEaten>();
				}
				return PastMealsEaten._instance;
			}
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
		}

		public static void Clear()
		{
			PastMealsEaten._instance = null;
			
		}

		public int GetVarietyCost(GameObject go, string foodId)
		{
			this.EnsureDuplicantTracked(go);
			int gameObjectId = this.GetGameObjectId(go);
			if (!this.TimeSinceAte.ContainsKey(gameObjectId) || !this.TimeSinceAte[gameObjectId].ContainsKey(foodId))
			{
				return 0;
			}
			return Mathf.Max(0, Settings.Instance.MaxMealsCounted - this.TimeSinceAte[gameObjectId][foodId]);
		}

		public void RegisterNewMeal(GameObject go, string foodId)
		{
			this.EnsureDuplicantTracked(go);
			int gameObjectId = this.GetGameObjectId(go);
			if (!this.TimeSinceAte[gameObjectId].ContainsKey(foodId))
			{
				this.TimeSinceAte[gameObjectId].Add(foodId, 0);
			}
			else
			{
				this.TimeSinceAte[gameObjectId][foodId] = 0;
			}
			List<string> list = new List<string>();
			foreach (string item in this.TimeSinceAte[gameObjectId].Keys)
			{
				list.Add(item);
			}
			foreach (string text in list)
			{
				if (this.TimeSinceAte[gameObjectId][text] < Settings.Instance.MaxMealsCounted)
				{
					Dictionary<string, int> dictionary = this.TimeSinceAte[gameObjectId];
					string key = text;
					dictionary[key]++;
				}
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002484 File Offset: 0x00000684
		public void StopTrackingDeadDupe(GameObject deadDupe)
		{
			if (this.DuplicantIdsCache == null)
			{
				return;
			}
			if (this.DuplicantIdsCache.ContainsKey(deadDupe))
			{
				this.DuplicantIdsCache.Remove(deadDupe);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024B0 File Offset: 0x000006B0
		public int GetUniqueMealsCount(GameObject go)
		{
			this.EnsureDuplicantTracked(go);
			int num = 0;
			int gameObjectId = this.GetGameObjectId(go);
			using (Dictionary<string, int>.ValueCollection.Enumerator enumerator = this.TimeSinceAte[gameObjectId].Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current < Settings.Instance.MaxMealsCounted)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002534 File Offset: 0x00000734
		private void EnsureDuplicantTracked(GameObject go)
		{
			if (this.TimeSinceAte == null)
			{
				this.TimeSinceAte = new Dictionary<int, Dictionary<string, int>>();
			}
			int gameObjectId = this.GetGameObjectId(go);
			if (!this.TimeSinceAte.ContainsKey(gameObjectId))
			{
				this.TimeSinceAte.Add(gameObjectId, new Dictionary<string, int>());
			}
			if (this.TimeSinceAte[gameObjectId] == null)
			{
				this.TimeSinceAte[gameObjectId] = new Dictionary<string, int>();
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000025A8 File Offset: 0x000007A8
		private int GetGameObjectId(GameObject go)
		{
			if (this.DuplicantIdsCache == null)
			{
				this.DuplicantIdsCache = new Dictionary<GameObject, int>();
			}
			if (!this.DuplicantIdsCache.ContainsKey(go))
			{
				this.DuplicantIdsCache.Add(go, go.GetComponent<KPrefabID>().InstanceID);
			}
			return this.DuplicantIdsCache[go];
		}

		// Token: 0x04000002 RID: 2
		[Serialize]
		public Dictionary<int, Dictionary<string, int>> TimeSinceAte;

		// Token: 0x04000003 RID: 3
		private Dictionary<GameObject, int> DuplicantIdsCache;

		// Token: 0x04000004 RID: 4
		private static PastMealsEaten _instance;
	}
}
