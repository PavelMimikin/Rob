using Unity.Collections;

namespace Models.MathUtils.GJKData
{
	public struct GJKSimplexData
	{
		public int VerticesCount;

		public NativeArray<GJKSimplexVertexData> Vertices;

		public void Dispose()
		{
		}
	}
}
