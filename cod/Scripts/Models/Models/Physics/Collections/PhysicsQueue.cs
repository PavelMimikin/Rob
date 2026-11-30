using Models.Physics.Collections.Data;

namespace Models.Physics.Collections
{
	public static class PhysicsQueue
	{
		public const int NullPointer = -1;

		public static PhysicsQueueData<T> Build<T>(int capacity) where T : struct
		{
			return null;
		}

		public static PhysicsQueueData<T> Build<T>() where T : struct
		{
			return null;
		}

		public static void Clear<T>(PhysicsQueueData<T> data) where T : struct
		{
		}

		public static int GetSize<T>(PhysicsQueueData<T> data) where T : struct
		{
			return 0;
		}

		public static ref T Enqueue<T>(PhysicsQueueData<T> data) where T : struct
		{
			throw null;
		}

		public static ref T Dequeue<T>(PhysicsQueueData<T> data) where T : struct
		{
			throw null;
		}

		private static void Expand<T>(PhysicsQueueData<T> data, int capacity) where T : struct
		{
		}
	}
}
