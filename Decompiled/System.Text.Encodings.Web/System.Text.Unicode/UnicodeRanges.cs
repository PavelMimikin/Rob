using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Unicode;

public static class UnicodeRanges
{
	private static UnicodeRange _all;

	private static UnicodeRange _u0000;

	public static UnicodeRange All => null;

	public static UnicodeRange BasicLatin => null;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UnicodeRange CreateRange([NotNull] ref UnicodeRange range, char first, char last)
	{
		return null;
	}
}
