using System;
using System.Collections.Generic;

namespace Unity.Collections
{
	internal sealed class NativeParallelMultiHashMapDebuggerTypeProxy<TKey, TValue> where TKey : struct, IEquatable<TKey> where TValue : struct
	{
		private NativeParallelMultiHashMap<TKey, TValue> m_Target;

		public List<ListPair<TKey, List<TValue>>> Items
		{
			get
			{
				return null;
			}
		}

		public NativeParallelMultiHashMapDebuggerTypeProxy(NativeParallelMultiHashMap<TKey, TValue> target)
		{
		}
	}
}
