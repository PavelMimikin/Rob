using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal
{
	internal static class ImmutableByteArrayInterop
	{
		[StructLayout(LayoutKind.Explicit)]
		private struct ByteArrayUnion
		{
			[FieldOffset(0)]
			internal byte[] UnderlyingArray;

			[FieldOffset(0)]
			internal System.Collections.Immutable.ImmutableArray<byte> ImmutableArray;
		}

		internal static System.Collections.Immutable.ImmutableArray<byte> DangerousCreateFromUnderlyingArray([Nullable(2)] ref byte[] array)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		internal static byte[] DangerousGetUnderlyingArray(System.Collections.Immutable.ImmutableArray<byte> array)
		{
			return null;
		}
	}
}
