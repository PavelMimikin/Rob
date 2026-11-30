using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.Collections.PriorityCollections.Data;

namespace Models.Utils.Collections.PriorityCollections
{
	public static class PriorityQueue
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static PriorityQueueData<T> BuildData<T>(IComparer<T> comparer, int capacity = 32)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsEmpty<T>(PriorityQueueData<T> data)
		{
			return false;
		}

		public static void Enqueue<T>(PriorityQueueData<T> data, T item)
		{
		}

		public static T Dequeue<T>(PriorityQueueData<T> data)
		{
			return default(T);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Clear<T>(PriorityQueueData<T> data)
		{
		}

		private static void HeapifyUp<T>(PriorityQueueData<T> data, int i)
		{
		}

		private static void HeapifyDown<T>(PriorityQueueData<T> data, int i)
		{
		}

		private static void IncSize<T>(PriorityQueueData<T> data)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void DecSize<T>(PriorityQueueData<T> data)
		{
		}
	}
}
