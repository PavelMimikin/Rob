using System.Collections.Generic;

namespace DevToDev.Core.External.Tools.Extensions
{
	internal static class EnumerableExtension
	{
		public static bool IsNullOrEmpty<T>(this IEnumerable<T> enumerable)
		{
			return false;
		}
	}
}
