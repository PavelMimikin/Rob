using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class BlobWriterImpl
	{
		internal const int SingleByteCompressedIntegerMaxValue = 127;

		internal const int TwoByteCompressedIntegerMaxValue = 16383;

		internal const int MaxCompressedIntegerValue = 536870911;

		internal const int MinSignedCompressedIntegerValue = -268435456;

		internal const int MaxSignedCompressedIntegerValue = 268435455;

		internal static int GetCompressedIntegerSize(int value)
		{
			return 0;
		}

		internal static void WriteCompressedInteger(ref BlobWriter writer, uint value)
		{
		}

		internal static void WriteCompressedInteger(BlobBuilder writer, uint value)
		{
		}

		internal static void WriteCompressedSignedInteger(ref BlobWriter writer, int value)
		{
		}

		internal static void WriteCompressedSignedInteger(BlobBuilder writer, int value)
		{
		}

		[NullableContext(2)]
		internal static void WriteConstant(ref BlobWriter writer, object value)
		{
		}

		internal static void WriteConstant(BlobBuilder writer, [Nullable(2)] object value)
		{
		}
	}
}
