using System;
using System.Runtime.CompilerServices;

namespace HoldConstruction
{
	
	public static class AuxDataExtensions
	{
		
		private static bool GetAuxData<T, A>(this T target, out A aux, bool createIfAbsent = true) where T : class where A : BaseAuxData<T>, new()
		{
			aux = ((target == null) ? default(A) : AuxDataExtensions.Table<T, A>.Get(target, createIfAbsent));
			return aux != null;
		}

		public static Deconstructable_Patches.AuxData GetAuxData(this Deconstructable target, bool createIfAbsent = true)
		{
			Deconstructable_Patches.AuxData result;
			if (!target.GetAuxData(out result, createIfAbsent))
			{
				return null;
			}
			return result;
		}

		
		public static bool RemoveAuxData(this Deconstructable target)
		{
			return AuxDataExtensions.Table<Deconstructable, Deconstructable_Patches.AuxData>.Remove(target);
		}

		
		public static PriorityScreen_Patches.AuxData GetAuxData(this PriorityScreen target, bool createIfAbsent = true)
		{
			PriorityScreen_Patches.AuxData result;
			if (!target.GetAuxData(out result, createIfAbsent))
			{
				return null;
			}
			return result;
		}

		
		public static bool RemoveAuxData(this PriorityScreen target)
		{
			return AuxDataExtensions.Table<PriorityScreen, PriorityScreen_Patches.AuxData>.Remove(target);
		}

		
		public static Constructable_Patches.AuxData GetAuxData(this Constructable target, bool createIfAbsent = true)
		{
			Constructable_Patches.AuxData result;
			if (!target.GetAuxData(out result, createIfAbsent))
			{
				return null;
			}
			return result;
		}

		
		public static HoverTextConfiguration_Patches.AuxData GetAuxData(this HoverTextConfiguration target, bool createIfAbsent = true)
		{
			HoverTextConfiguration_Patches.AuxData result;
			if (!target.GetAuxData(out result, createIfAbsent))
			{
				return null;
			}
			return result;
		}

		
		public static bool RemoveAuxData(this Constructable target)
		{
			return AuxDataExtensions.Table<Constructable, Constructable_Patches.AuxData>.Remove(target);
		}

		
		private static class Table<T, A> where T : class where A : BaseAuxData<T>, new()
		{
			
			public static A Get(T target, bool createIfAbsent = true)
			{
				if (target == null)
				{
					return default(A);
				}
				if (createIfAbsent)
				{
					return AuxDataExtensions.Table<T, A>.auxdata.GetValue(target, delegate(T t)
					{
						A a = Activator.CreateInstance<A>();
						a.Target = t;
						return a;
					});
				}
				A result;
				if (!AuxDataExtensions.Table<T, A>.auxdata.TryGetValue(target, out result))
				{
					return default(A);
				}
				return result;
			}

			
			public static bool Remove(T target)
			{
				return target != null && AuxDataExtensions.Table<T, A>.auxdata.Remove(target);
			}

			
			private static ConditionalWeakTable<T, A> auxdata = new ConditionalWeakTable<T, A>();
		}
	}
}
