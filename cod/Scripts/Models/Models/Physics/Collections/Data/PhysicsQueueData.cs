namespace Models.Physics.Collections.Data
{
	public class PhysicsQueueData<T> where T : struct
	{
		public T[] Nodes;

		public int StartPointer;

		public int EndPointer;
	}
}
