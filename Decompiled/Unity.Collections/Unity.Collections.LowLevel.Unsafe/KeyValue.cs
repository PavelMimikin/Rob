using System;
using System.Diagnostics;

namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Key = {Key}, Value = {Value}")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[]
{
	typeof(int),
	typeof(int)
})]
public struct KeyValue<TKey, TValue> where TKey : struct, IEquatable<TKey> where TValue : struct
{
	internal unsafe UnsafeParallelHashMapData* m_Buffer;

	internal int m_Index;

	internal int m_Next;

	public static KeyValue<TKey, TValue> Null => default;

	public TKey Key => default;

	public ref TValue Value
	{
		get
		{
			throw null;
		}
	}

	public bool GetKeyValue(out TKey key, out TValue value)
	{
		key = default;
		value = default;
		return false;
	}
}
