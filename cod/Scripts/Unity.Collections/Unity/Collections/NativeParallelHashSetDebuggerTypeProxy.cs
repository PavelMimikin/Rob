using System;
using System.Collections.Generic;

namespace Unity.Collections
{
	internal sealed class NativeParallelHashSetDebuggerTypeProxy<T> where T : struct, IEquatable<T>
	{
		private NativeParallelHashSet<T> Data;

		public List<T> Items
		{
			get
			{
				return null;
			}
		}

		public NativeParallelHashSetDebuggerTypeProxy(NativeParallelHashSet<T> data)
		{
		}
	}
}
