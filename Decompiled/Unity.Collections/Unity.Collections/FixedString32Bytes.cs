using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Properties;
using UnityEngine;

namespace Unity.Collections;

[Serializable]
[StructLayout(LayoutKind.Sequential, Size = 32)]
[GenerateTestsForBurstCompatibility]
public struct FixedString32Bytes : INativeList<byte>, IIndexable<byte>, IUTF8Bytes, IComparable<string>, IEquatable<string>, IComparable<FixedString32Bytes>, IEquatable<FixedString32Bytes>, IComparable<FixedString64Bytes>, IEquatable<FixedString64Bytes>, IComparable<FixedString128Bytes>, IEquatable<FixedString128Bytes>, IComparable<FixedString512Bytes>, IEquatable<FixedString512Bytes>, IComparable<FixedString4096Bytes>, IEquatable<FixedString4096Bytes>
{
	public struct Enumerator(FixedString32Bytes other) : IEnumerator
	{
		private FixedString32Bytes target = default;

		private int offset = 0;

		private Unicode.Rune current = default;

		public Unicode.Rune Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current => null;

		public void Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	internal const ushort utf8MaxLengthInBytes = 29;

	[SerializeField]
	internal ushort utf8LengthInBytes = 0;

	[SerializeField]
	internal FixedBytes30 bytes = default;

	public static int UTF8MaxLengthInBytes => 0;

	[CreateProperty]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public string Value => null;

	public int Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		readonly get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Capacity
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		readonly get
		{
			return 0;
		}
		set
		{
		}
	}

	public readonly bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public byte this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		readonly get
		{
			return 0;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe readonly byte* GetUnsafePtr()
	{
		return null;
	}

	public bool TryResize(int newLength, NativeArrayOptions clearOptions = (NativeArrayOptions)1)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref byte ElementAt(int index)
	{
		throw null;
	}

	public void Clear()
	{
	}

	public void Add(in byte value)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public int CompareTo(string other)
	{
		return 0;
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public bool Equals(string other)
	{
		return false;
	}

	public ref FixedList32Bytes<byte> AsFixedList()
	{
		throw null;
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public FixedString32Bytes(string source)
	{
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	internal CopyError Initialize(string source)
	{
		return CopyError.None;
	}

	public FixedString32Bytes(Unicode.Rune rune, int count = 1)
	{
	}

	internal FormatError Initialize(Unicode.Rune rune, int count = 1)
	{
		return FormatError.None;
	}

	internal unsafe FormatError Initialize(byte* srcBytes, int srcLength)
	{
		return FormatError.None;
	}

	public FixedString32Bytes(NativeText.ReadOnly other)
	{
	}

	public FixedString32Bytes(in UnsafeText other)
	{
	}

	public int CompareTo(FixedString32Bytes other)
	{
		return 0;
	}

	public FixedString32Bytes(in FixedString32Bytes other)
	{
	}

	internal FormatError Initialize(in FixedString32Bytes other)
	{
		return FormatError.None;
	}

	public static bool operator ==(in FixedString32Bytes a, in FixedString32Bytes b)
	{
		return false;
	}

	public static bool operator !=(in FixedString32Bytes a, in FixedString32Bytes b)
	{
		return false;
	}

	public bool Equals(FixedString32Bytes other)
	{
		return false;
	}

	public int CompareTo(FixedString64Bytes other)
	{
		return 0;
	}

	public FixedString32Bytes(in FixedString64Bytes other)
	{
	}

	internal FormatError Initialize(in FixedString64Bytes other)
	{
		return FormatError.None;
	}

	public static bool operator ==(in FixedString32Bytes a, in FixedString64Bytes b)
	{
		return false;
	}

	public static bool operator !=(in FixedString32Bytes a, in FixedString64Bytes b)
	{
		return false;
	}

	public bool Equals(FixedString64Bytes other)
	{
		return false;
	}

	public static implicit operator FixedString64Bytes(in FixedString32Bytes fs)
	{
		return default;
	}

	public int CompareTo(FixedString128Bytes other)
	{
		return 0;
	}

	public FixedString32Bytes(in FixedString128Bytes other)
	{
	}

	internal FormatError Initialize(in FixedString128Bytes other)
	{
		return FormatError.None;
	}

	public static bool operator ==(in FixedString32Bytes a, in FixedString128Bytes b)
	{
		return false;
	}

	public static bool operator !=(in FixedString32Bytes a, in FixedString128Bytes b)
	{
		return false;
	}

	public bool Equals(FixedString128Bytes other)
	{
		return false;
	}

	public static implicit operator FixedString128Bytes(in FixedString32Bytes fs)
	{
		return default;
	}

	public int CompareTo(FixedString512Bytes other)
	{
		return 0;
	}

	public FixedString32Bytes(in FixedString512Bytes other)
	{
	}

	internal FormatError Initialize(in FixedString512Bytes other)
	{
		return FormatError.None;
	}

	public static bool operator ==(in FixedString32Bytes a, in FixedString512Bytes b)
	{
		return false;
	}

	public static bool operator !=(in FixedString32Bytes a, in FixedString512Bytes b)
	{
		return false;
	}

	public bool Equals(FixedString512Bytes other)
	{
		return false;
	}

	public static implicit operator FixedString512Bytes(in FixedString32Bytes fs)
	{
		return default;
	}

	public int CompareTo(FixedString4096Bytes other)
	{
		return 0;
	}

	public FixedString32Bytes(in FixedString4096Bytes other)
	{
	}

	internal FormatError Initialize(in FixedString4096Bytes other)
	{
		return FormatError.None;
	}

	public static bool operator ==(in FixedString32Bytes a, in FixedString4096Bytes b)
	{
		return false;
	}

	public static bool operator !=(in FixedString32Bytes a, in FixedString4096Bytes b)
	{
		return false;
	}

	public bool Equals(FixedString4096Bytes other)
	{
		return false;
	}

	public static implicit operator FixedString4096Bytes(in FixedString32Bytes fs)
	{
		return default;
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public static bool operator ==(in FixedString32Bytes a, string b)
	{
		return false;
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public static bool operator !=(in FixedString32Bytes a, string b)
	{
		return false;
	}

	[ExcludeFromBurstCompatTesting("Takes managed string")]
	public static implicit operator FixedString32Bytes(string b)
	{
		return default;
	}

	[ExcludeFromBurstCompatTesting("Returns managed string")]
	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	[ExcludeFromBurstCompatTesting("Takes managed object")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private readonly void CheckIndexInRange(int index)
	{
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckLengthInRange(int length)
	{
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckCapacityInRange(int capacity)
	{
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckCopyError(CopyError error, string source)
	{
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckFormatError(FormatError error)
	{
	}
}
