using System.Runtime.CompilerServices;

namespace Sentry.Force.Crc32
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SafeProxy
	{
		private const uint Poly = 3988292384u;

		private readonly uint[] _table;

		internal SafeProxy()
		{
		}

		protected void Init(uint poly)
		{
		}

		public uint Append(uint crc, byte[] input, int offset, int length)
		{
			return 0u;
		}
	}
}
