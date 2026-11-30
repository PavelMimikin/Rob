namespace Models.Physics.Collections.Data
{
	public class PhysicsListData<T> where T : struct
	{
		public int Count;

		public T[] Nodes;
	}
}
