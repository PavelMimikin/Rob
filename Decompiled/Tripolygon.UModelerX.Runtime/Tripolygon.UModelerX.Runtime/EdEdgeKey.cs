namespace Tripolygon.UModelerX.Runtime;

public struct EdEdgeKey
{
	public int vertexID0 = 0;

	public int vertexID1 = 0;

	public bool IsVertex => false;

	public EdEdgeKey(int inVertexID0, int inVertexID1)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
