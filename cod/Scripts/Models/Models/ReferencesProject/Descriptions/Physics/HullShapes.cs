using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.ReferencesProject.Descriptions.Physics
{
	public static class HullShapes
	{
		public static HullShapeData New(int vertexCount, NativeArray<float3> vertices, int edgeCount, NativeArray<HullHalfEdgeData> edges, int faceCount, NativeArray<HullFaceData> faces, NativeArray<PlaneData> planes, int faceMaxVertexCount, float3 localBoundingBoxSize)
		{
			return default(HullShapeData);
		}
	}
}
