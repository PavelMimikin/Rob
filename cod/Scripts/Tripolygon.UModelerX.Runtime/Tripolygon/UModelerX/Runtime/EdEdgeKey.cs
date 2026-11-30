namespace Tripolygon.UModelerX.Runtime
{
	public struct EdEdgeKey
	{
		public int vertexID0;

		public int vertexID1;

		public bool IsVertex
		{
			get
			{
				return false;
			}
		}

		public EdEdgeKey(int inVertexID0, int inVertexID1)
		{
			vertexID0 = 0;
			vertexID1 = 0;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
