using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class CollectionUtils
	{
		[NullableContext(0)]
		private static class EmptyArrayContainer<T>
		{
			[Nullable(1)]
			public static readonly T[] Empty;
		}

		public static bool IsNullOrEmpty<T>(ICollection<T> collection)
		{
			return false;
		}

		public static void AddRange<T>(this IList<T> initial, IEnumerable<T> collection)
		{
		}

		public static bool IsDictionaryType(Type type)
		{
			return false;
		}

		public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType)
		{
			return null;
		}

		public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType)
		{
			return null;
		}

		public static bool AddDistinct<T>(this IList<T> list, T value)
		{
			return false;
		}

		public static bool AddDistinct<T>(this IList<T> list, T value, IEqualityComparer<T> comparer)
		{
			return false;
		}

		public static bool ContainsValue<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
		{
			return false;
		}

		public static bool AddRangeDistinct<T>(this IList<T> list, IEnumerable<T> values, IEqualityComparer<T> comparer)
		{
			return false;
		}

		public static int IndexOf<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
		{
			return 0;
		}

		public static bool Contains<T>(this List<T> list, T value, IEqualityComparer comparer)
		{
			return false;
		}

		public static int IndexOfReference<T>(this List<T> list, T item)
		{
			return 0;
		}

		public static void FastReverse<T>(this List<T> list)
		{
		}

		private static IList<int> GetDimensions(IList values, int dimensionsCount)
		{
			return null;
		}

		private static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, int[] indices)
		{
		}

		private static object JaggedArrayGetValue(IList values, int[] indices)
		{
			return null;
		}

		public static Array ToMultidimensionalArray(IList values, Type type, int rank)
		{
			return null;
		}

		public static T[] ArrayEmpty<T>()
		{
			return null;
		}
	}
}
