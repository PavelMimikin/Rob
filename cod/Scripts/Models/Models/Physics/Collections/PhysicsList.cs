using System.Runtime.CompilerServices;
using Models.Physics.Collections.Data;

namespace Models.Physics.Collections
{
	public static class PhysicsList
	{
		public static PhysicsListData<T> Build<T>(int capacity) where T : struct
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static PhysicsListData<T> Build<T>() where T : struct
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Clear<T>(PhysicsListData<T> data) where T : struct
		{
		}

		public static int Add<T>(PhysicsListData<T> data) where T : struct
		{
			return 0;
		}

		public static int Add<T>(PhysicsListData<T> data, int n) where T : struct
		{
			return 0;
		}

		public static void Remove<T>(PhysicsListData<T> data, int index) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void Expand<T>(PhysicsListData<T> data, int capacity) where T : struct
		{
		}
	}
}
