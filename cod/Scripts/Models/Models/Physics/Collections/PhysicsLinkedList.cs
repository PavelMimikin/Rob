using System;
using System.Runtime.CompilerServices;
using Models.Physics.Collections.Data;

namespace Models.Physics.Collections
{
	public static class PhysicsLinkedList
	{
		public static PhysicsLinkedListData<T> Build<T>(int capacity) where T : struct
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Clear<T>(PhysicsLinkedListData<T> data) where T : struct
		{
		}

		public static int Add<T>(PhysicsLinkedListData<T> data) where T : struct
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Remove<T>(PhysicsLinkedListData<T> data, int id) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetNextId<T>(PhysicsLinkedListData<T> data) where T : struct
		{
			return 0;
		}

		public static void Sort<T>(PhysicsLinkedListData<T> data, Func<T[], int, int, int> comparator) where T : struct
		{
		}
	}
}
