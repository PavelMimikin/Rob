using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ByteSequenceComparer : IEqualityComparer<byte[]>, IEqualityComparer<System.Collections.Immutable.ImmutableArray<byte>>
	{
		[Nullable(1)]
		internal static readonly ByteSequenceComparer Instance;

		private ByteSequenceComparer()
		{
		}

		internal static bool Equals(System.Collections.Immutable.ImmutableArray<byte> x, System.Collections.Immutable.ImmutableArray<byte> y)
		{
			return false;
		}

		[NullableContext(1)]
		internal static bool Equals(byte[] left, int leftStart, byte[] right, int rightStart, int length)
		{
			return false;
		}

		[NullableContext(2)]
		internal static bool Equals(byte[] left, byte[] right)
		{
			return false;
		}

		[NullableContext(1)]
		internal static int GetHashCode(byte[] x)
		{
			return 0;
		}

		internal static int GetHashCode(System.Collections.Immutable.ImmutableArray<byte> x)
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

		bool IEqualityComparer<System.Collections.Immutable.ImmutableArray<byte>>.Equals(System.Collections.Immutable.ImmutableArray<byte> x, System.Collections.Immutable.ImmutableArray<byte> y)
		{
			return false;
		}

		int IEqualityComparer<System.Collections.Immutable.ImmutableArray<byte>>.GetHashCode(System.Collections.Immutable.ImmutableArray<byte> x)
		{
			return 0;
		}
	}
}
