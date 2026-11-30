using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class BlobUtilities
	{
		public const int SizeOfSerializedDecimal = 13;

		public const int SizeOfGuid = 16;

		[NullableContext(0)]
		public unsafe static byte[] ReadBytes(byte* buffer, int byteCount)
		{
			return null;
		}

		[NullableContext(0)]
		public unsafe static System.Collections.Immutable.ImmutableArray<byte> ReadImmutableBytes(byte* buffer, int byteCount)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public static void WriteBytes(this byte[] buffer, int start, byte value, int byteCount)
		{
		}

		public static void WriteDouble(this byte[] buffer, int start, double value)
		{
		}

		public static void WriteSingle(this byte[] buffer, int start, float value)
		{
		}

		public static void WriteByte(this byte[] buffer, int start, byte value)
		{
		}

		public static void WriteUInt16(this byte[] buffer, int start, ushort value)
		{
		}

		public static void WriteUInt16BE(this byte[] buffer, int start, ushort value)
		{
		}

		public static void WriteUInt32BE(this byte[] buffer, int start, uint value)
		{
		}

		public static void WriteUInt32(this byte[] buffer, int start, uint value)
		{
		}

		public static void WriteUInt64(this byte[] buffer, int start, ulong value)
		{
		}

		public static void WriteDecimal(this byte[] buffer, int start, decimal value)
		{
		}

		public static void WriteGuid(this byte[] buffer, int start, Guid value)
		{
		}

		[NullableContext(0)]
		public unsafe static void WriteUTF8([Nullable(1)] this byte[] buffer, int start, char* charPtr, int charCount, int byteCount, bool allowUnpairedSurrogates)
		{
		}

		internal static int GetUTF8ByteCount(string str)
		{
			return 0;
		}

		[NullableContext(0)]
		internal unsafe static int GetUTF8ByteCount(char* str, int charCount)
		{
			return 0;
		}

		[NullableContext(0)]
		internal unsafe static int GetUTF8ByteCount(char* str, int charCount, int byteLimit, out char* remainder)
		{
			Unsafe.As<char*, @null>(ref remainder) = null;
			return 0;
		}

		internal static bool IsSurrogateChar(int c)
		{
			return false;
		}

		internal static bool IsHighSurrogateChar(int c)
		{
			return false;
		}

		internal static bool IsLowSurrogateChar(int c)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void ValidateRange(int bufferLength, int start, int byteCount, string byteCountParameterName)
		{
		}

		internal static int GetUserStringByteLength(int characterCount)
		{
			return 0;
		}

		internal static byte GetUserStringTrailingByte(string str)
		{
			return 0;
		}
	}
}
