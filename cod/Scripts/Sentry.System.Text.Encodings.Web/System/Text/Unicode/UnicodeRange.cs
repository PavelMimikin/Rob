using System.Runtime.CompilerServices;

namespace System.Text.Unicode
{
	internal sealed class UnicodeRange
	{
		public int FirstCodePoint { get; private set; }

		public int Length { get; private set; }

		public UnicodeRange(int firstCodePoint, int length)
		{
		}

		[NullableContext(1)]
		public static UnicodeRange Create(char firstCharacter, char lastCharacter)
		{
			return null;
		}
	}
}
