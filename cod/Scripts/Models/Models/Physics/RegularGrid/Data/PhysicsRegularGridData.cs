using Models.Physics.Collections.Data;

namespace Models.Physics.RegularGrid.Data
{
	public class PhysicsRegularGridData
	{
		public int NodesCountX;

		public int NodesCountY;

		public int NodesCountZ;

		public float StartX;

		public float StartY;

		public float StartZ;

		public float NodeSize;

		public PhysicsRegularGridNodeData[] Nodes;

		public PhysicsLinkedListData<PhysicsRegularGridItemData> Items;

		public PhysicsLinkedListData<PhysicsRegularGridLinkData> Links;
	}
}
