using System.Runtime.CompilerServices;

namespace System.Text.Encodings.Web
{
	internal struct AllowedBmpCodePointsBitmap
	{
		private const int BitmapLengthInDWords = 2048;

		private unsafe fixed uint Bitmap[2048];

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AllowChar(char value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void ForbidChar(char value)
		{
		}

		public void ForbidHtmlCharacters()
		{
		}

		public void ForbidUndefinedCharacters()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public bool IsCharAllowed(char value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public bool IsCodePointAllowed(uint value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void _GetIndexAndOffset(uint value, [System.Runtime.CompilerServices.NativeInteger] out UIntPtr index, out int offset)
		{
			index = default(UIntPtr);
			offset = default(int);
		}
	}
}
