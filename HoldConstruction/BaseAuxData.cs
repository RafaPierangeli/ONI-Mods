using System;

namespace HoldConstruction
{
	
	public class BaseAuxData<T> where T : class
	{
		
		public T Target
		{
			get
			{
				T result;
				if (!this.target.TryGetTarget(out result))
				{
					return default(T);
				}
				return result;
			}
			set
			{
				this.target = new WeakReference<T>(value);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000211A File Offset: 0x0000031A
		public override string ToString()
		{
			return string.Format("{0}({1})", base.GetType().FullName, this.Target);
		}

		// Token: 0x0400000D RID: 13
		private WeakReference<T> target;
	}
}
