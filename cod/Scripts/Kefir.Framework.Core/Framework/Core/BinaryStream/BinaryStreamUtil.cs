using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Core.BinaryStream
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class BinaryStreamUtil
	{
		public const int BitsBufferSizeInBytes = 8;

		public const int BitsInByteCount = 8;

		public const int BitsForByteShift = 3;

		public const int BitsBufferSize = 64;

		public const int FloatBitCount = 32;

		public const int DoubleBitCount = 64;

		public static readonly Encoding StringEncoding;

		public const int MaxBytesLength = int.MaxValue;

		public const int MaxStringLength = 536870911;

		public const int MaxBytesPerCharacter = 4;

		private static readonly sbyte[] _bitPatternToLog2;

		private const ulong _tableMultiplicator = 7783611145303519083uL;

		public static ulong GetMask(int bitCount)
		{
			return 0uL;
		}

		public static byte BitSize(ulong v)
		{
			return 0;
		}

		public static byte BitSize(uint v)
		{
			return 0;
		}

		public static byte BitSize(ushort v)
		{
			return 0;
		}

		public static byte BitSize(byte v)
		{
			return 0;
		}

		public static int Sign_0_1(int n)
		{
			return 0;
		}
	}
}
