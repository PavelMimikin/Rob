namespace Models.Physics.BVHTree
{
	public struct BVHTreeNode
	{
		public float MinX;

		public float MinY;

		public float MinZ;

		public float MaxX;

		public float MaxY;

		public float MaxZ;

		public int Parent;

		public int Child1;

		public int Child2;

		public int UserData;
	}
}
