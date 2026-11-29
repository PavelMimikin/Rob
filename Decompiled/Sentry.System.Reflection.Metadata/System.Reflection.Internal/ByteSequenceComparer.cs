using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Reflection.Internal;

internal sealed class ByteSequenceComparer : IEqualityComparer<byte[]>, IEqualityComparer<ImmutableArray<byte>>
{
	internal static readonly ByteSequenceComparer Instance;

	private ByteSequenceComparer()
	{
	}

	internal static bool Equals(ImmutableArray<byte> x, ImmutableArray<byte> y)
	{
		return false;
	}

	internal static bool Equals(byte[] left, int leftStart, byte[] right, int rightStart, int length)
	{
		return false;
	}

	internal static bool Equals(byte[]? left, byte[]? right)
	{
		return false;
	}

	internal static int GetHashCode(byte[] x)
	{
		return 0;
	}

	internal static int GetHashCode(ImmutableArray<byte> x)
	{
		return 0;
	}

	bool IEqualityComparer<byte[]>.Equals(byte[] x, byte[] y)
	{
		return false;
	}

	int IEqualityComparer<byte[]>.GetHashCode(byte[] x)
	{
		return 0;
	}

	bool IEqualityComparer<ImmutableArray<byte>>.Equals(ImmutableArray<byte> x, ImmutableArray<byte> y)
	{
		return false;
	}

	int IEqualityComparer<ImmutableArray<byte>>.GetHashCode(ImmutableArray<byte> x)
	{
		return 0;
	}
}
