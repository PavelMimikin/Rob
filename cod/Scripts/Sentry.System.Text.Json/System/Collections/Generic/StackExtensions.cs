using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic
{
	internal static class StackExtensions
	{
		public static bool TryPeek<T>(this Stack<T> stack, [MaybeNullWhen(false)] out T result)
		{
			result = default(T);
			return false;
		}

		public static bool TryPop<T>(this Stack<T> stack, [MaybeNullWhen(false)] out T result)
		{
			result = default(T);
			return false;
		}
	}
}
