using Models.Physics.Shapes.Data.Common;
using References.Attributes;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Data.Hull
{
	[BinarySerializable]
	public struct HullShapeData
	{
		public int VertexCount;

		public int EdgeCount;

		public int FaceCount;

		public int FaceMaxVertexCount;

		public NativeArray<float3> Vertices;

		public NativeArray<HullHalfEdgeData> Edges;

		public NativeArray<HullFaceData> Faces;

		public NativeArray<PlaneData> Planes;

		public float3 LocalBoundingBoxSize;
	}
}
