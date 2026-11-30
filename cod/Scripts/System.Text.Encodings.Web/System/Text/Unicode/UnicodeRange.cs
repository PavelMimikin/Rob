using System.Runtime.CompilerServices;

namespace System.Text.Unicode
{
	public sealed class UnicodeRange
	{
		[CompilerGenerated]
		private readonly int _003CFirstCodePoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CLength_003Ek__BackingField;

		public int FirstCodePoint
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstCodePoint_003Ek__BackingField;
			}
		}

		public int Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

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
