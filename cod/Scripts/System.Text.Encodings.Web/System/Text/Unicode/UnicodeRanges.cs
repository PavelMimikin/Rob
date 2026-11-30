using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Unicode
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class UnicodeRanges
	{
		private static UnicodeRange _all;

		private static UnicodeRange _u0000;

		public static UnicodeRange All
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange BasicLatin
		{
			get
			{
				return null;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static UnicodeRange CreateRange([NotNull] ref UnicodeRange range, char first, char last)
		{
			return null;
		}
	}
}
