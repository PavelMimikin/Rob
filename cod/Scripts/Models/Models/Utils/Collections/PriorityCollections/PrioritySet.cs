using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.Collections.PriorityCollections.Data;

namespace Models.Utils.Collections.PriorityCollections
{
	public static class PrioritySet
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PrioritySetData<T> BuildData<T>(IComparer<T> comparer, int capacity = 32)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsEmpty<T>(PrioritySetData<T> data)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Size<T>(PrioritySetData<T> data)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T GetNodeByIndex<T>(PrioritySetData<T> data, int index)
		{
			return default(T);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T Min<T>(PrioritySetData<T> data)
		{
			return default(T);
		}

		public static bool Add<T>(PrioritySetData<T> data, T item)
		{
			return false;
		}

		public static bool Remove<T>(PrioritySetData<T> data, T item)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Clear<T>(PrioritySetData<T> data)
		{
		}

		private static int HeapifyUp<T>(PrioritySetData<T> data, int i)
		{
			return 0;
		}

		private static void HeapifyDown<T>(PrioritySetData<T> data, int i)
		{
		}

		private static void IncSize<T>(PrioritySetData<T> data)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void DecSize<T>(PrioritySetData<T> data)
		{
		}

		public static bool IsValidSort<T>(PrioritySetData<T> data)
		{
			return false;
		}

		private static bool IsValidSortIteration<T>(PrioritySetData<T> data, int i)
		{
			return false;
		}
	}
}
