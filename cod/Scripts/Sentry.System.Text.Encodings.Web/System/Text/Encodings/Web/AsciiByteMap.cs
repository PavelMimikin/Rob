using System.Runtime.CompilerServices;

namespace System.Text.Encodings.Web
{
	internal struct AsciiByteMap
	{
		private const int BufferSize = 128;

		private unsafe fixed byte Buffer[128];

		internal void InsertAsciiChar(char key, byte value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		internal bool TryLookup(Rune key, out byte value)
		{
			value = default(byte);
			return false;
		}
	}
}
