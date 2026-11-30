using System;
using System.Collections.Generic;

namespace Models.Utils.SerializeReferences
{
	public static class ReassembleExtensions
	{
		public static T2[] Reassemble<T1, T2>(this T1[] from, Func<T1, T2> convert)
		{
			return null;
		}

		public static IReadOnlyList<T2> Reassemble<T1, T2>(this IReadOnlyList<T1> from, Func<T1, T2> convert)
		{
			return null;
		}

		public static HashSet<T2> Reassemble<T1, T2>(this HashSet<T1> from, Func<T1, T2> convert)
		{
			return null;
		}

		public static Dictionary<TKey2, TValue2> Reassemble<TKey1, TKey2, TValue1, TValue2>(this IReadOnlyDictionary<TKey1, TValue1> from, Func<TKey1, TKey2> keyConvert, Func<TValue1, TValue2> valueConvert)
		{
			return null;
		}
	}
}
