using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance;

public static class StringExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref char DangerousGetReference(this string text)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref char DangerousGetReferenceAt(this string text, int i)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count(this string text, char c)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpanEnumerable<char> Enumerate(this string text)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpanTokenizer<char> Tokenize(this string text, char separator)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetDjb2HashCode(this string text)
	{
		return 0;
	}
}
