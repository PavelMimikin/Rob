namespace Models.Physics.Collections.Data
{
	public class PhysicsLinkedListData<T> where T : struct
	{
		public T[] Nodes;

		public PhysicsLinkedListLinksData Links;
	}
}
