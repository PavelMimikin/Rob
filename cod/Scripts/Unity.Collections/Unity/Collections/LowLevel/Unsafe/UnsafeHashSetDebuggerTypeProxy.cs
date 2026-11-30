using System;
using System.Collections.Generic;

namespace Unity.Collections.LowLevel.Unsafe
{
	internal sealed class UnsafeHashSetDebuggerTypeProxy<T> where T : struct, IEquatable<T>
	{
		private HashMapHelper<T> Data;

		public List<T> Items
		{
			get
			{
				return null;
			}
		}

		public UnsafeHashSetDebuggerTypeProxy(UnsafeHashSet<T> data)
		{
		}
	}
}
