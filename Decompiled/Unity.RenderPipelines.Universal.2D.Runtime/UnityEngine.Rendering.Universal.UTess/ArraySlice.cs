using System;
using System.Diagnostics;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering.Universal.UTess;

[DebuggerDisplay("Length = {Length}")]
[DebuggerTypeProxy(typeof(ArraySliceDebugView<>))]
internal unsafe struct ArraySlice<T>(NativeArray<T> array, int start, int length) : IEquatable<ArraySlice<T>> where T : struct
{
	[NativeDisableUnsafePtrRestriction]
	internal unsafe byte* m_Buffer = null;

	internal int m_Stride = 0;

	internal int m_Length = 0;

	public T this[int index]
	{
		get
		{
			return default;
		}
		[WriteAccessRequired]
		set
		{
		}
	}

	public int Stride => 0;

	public int Length => 0;

	public bool Equals(ArraySlice<T> other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(ArraySlice<T> left, ArraySlice<T> right)
	{
		return false;
	}

	public static bool operator !=(ArraySlice<T> left, ArraySlice<T> right)
	{
		return false;
	}

	public unsafe static ArraySlice<T> ConvertExistingDataToArraySlice(void* dataPointer, int stride, int length)
	{
		return default;
	}

	internal unsafe void* GetUnsafeReadOnlyPtr()
	{
		return null;
	}

	internal void CopyTo(T[] array)
	{
	}

	internal T[] ToArray()
	{
		return null;
	}
}
