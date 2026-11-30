using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Collections
{
	internal sealed class NativeHashSetDebuggerTypeProxy<T> where T : struct, IEquatable<T>
	{
		private unsafe HashMapHelper<T>* Data;

		public List<T> Items
		{
			get
			{
				return null;
			}
		}

		public NativeHashSetDebuggerTypeProxy(NativeHashSet<T> data)
		{
		}
	}
}
