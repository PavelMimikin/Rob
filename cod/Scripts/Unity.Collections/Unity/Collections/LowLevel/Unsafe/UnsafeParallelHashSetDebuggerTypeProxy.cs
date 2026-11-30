using System;
using System.Collections.Generic;

namespace Unity.Collections.LowLevel.Unsafe
{
	internal sealed class UnsafeParallelHashSetDebuggerTypeProxy<T> where T : struct, IEquatable<T>
	{
		private UnsafeParallelHashSet<T> Data;

		public List<T> Items
		{
			get
			{
				return null;
			}
		}

		public UnsafeParallelHashSetDebuggerTypeProxy(UnsafeParallelHashSet<T> data)
		{
		}
	}
}
