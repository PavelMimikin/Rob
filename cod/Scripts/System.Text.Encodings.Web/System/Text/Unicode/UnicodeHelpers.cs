using System.Runtime.CompilerServices;

namespace System.Text.Unicode
{
	internal static class UnicodeHelpers
	{
		private static ReadOnlySpan<byte> DefinedCharsBitmapSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<byte>);
			}
		}

		internal static ReadOnlySpan<byte> GetDefinedBmpCodePointsBitmapLittleEndian()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<byte>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void GetUtf16SurrogatePairFromAstralScalarValue(uint scalar, out char highSurrogate, out char lowSurrogate)
		{
			highSurrogate = default(char);
			lowSurrogate = default(char);
		}

		internal static int GetUtf8RepresentationForScalarValue(uint scalar)
		{
			return 0;
		}
	}
}
