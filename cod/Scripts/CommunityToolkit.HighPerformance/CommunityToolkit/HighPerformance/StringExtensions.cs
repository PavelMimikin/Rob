using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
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
		[NullableContext(0)]
		public static ReadOnlySpanEnumerable<char> Enumerate([Nullable(1)] this string text)
		{
			return default(ReadOnlySpanEnumerable<char>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public static ReadOnlySpanTokenizer<char> Tokenize([Nullable(1)] this string text, char separator)
		{
			return default(ReadOnlySpanTokenizer<char>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetDjb2HashCode(this string text)
		{
			return 0;
		}
	}
}
