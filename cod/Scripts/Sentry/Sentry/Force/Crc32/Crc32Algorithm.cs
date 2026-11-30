using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace Sentry.Force.Crc32
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class Crc32Algorithm : HashAlgorithm
	{
		private uint _currentCrc;

		private readonly bool _isBigEndian;

		private static readonly SafeProxy _proxy;

		public Crc32Algorithm()
		{
		}

		public Crc32Algorithm(bool isBigEndian = true)
		{
		}

		public static uint Append(uint initial, byte[] input, int offset, int length)
		{
			return 0u;
		}

		public static uint Append(uint initial, byte[] input)
		{
			return 0u;
		}

		public static uint Compute(byte[] input, int offset, int length)
		{
			return 0u;
		}

		public static uint Compute(byte[] input)
		{
			return 0u;
		}

		public static uint ComputeAndWriteToEnd(byte[] input, int offset, int length)
		{
			return 0u;
		}

		public static uint ComputeAndWriteToEnd(byte[] input)
		{
			return 0u;
		}

		public static bool IsValidWithCrcAtEnd(byte[] input, int offset, int lengthWithCrc)
		{
			return false;
		}

		public static bool IsValidWithCrcAtEnd(byte[] input)
		{
			return false;
		}

		public override void Initialize()
		{
		}

		protected override void HashCore(byte[] input, int offset, int length)
		{
		}

		protected override byte[] HashFinal()
		{
			return null;
		}

		private static uint AppendInternal(uint initial, byte[] input, int offset, int length)
		{
			return 0u;
		}
	}
}
