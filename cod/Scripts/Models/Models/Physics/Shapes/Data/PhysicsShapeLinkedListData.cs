using Models.Physics.Collections.Data;

namespace Models.Physics.Shapes.Data
{
	public class PhysicsShapeLinkedListData<T> where T : struct
	{
		public T[] Nodes;

		public int[] LocalTransformIds;

		public PhysicsLinkedListLinksData Links;
	}
}
