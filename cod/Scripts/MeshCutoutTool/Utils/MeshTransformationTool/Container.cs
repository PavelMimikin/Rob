using Unity.Collections;
using UnityEngine;

namespace Utils.MeshTransformationTool
{
	internal struct Container
	{
		public NativeReference<int> SubMeshCount;

		public NativeArray<int> SubMeshOffsets;

		public NativeList<Triangle> Triangles;

		public NativeList<Vertex> Vertices;

		public NativeList<Ref> Refs;

		public NativeList<Vector3> VertNormals;

		public NativeList<Vector4> VertTangents;

		public NativeList<Color> VertColors;

		public UVChannels<Vector2> VertUVs;

		public bool HasColor;

		public bool HasTangents;

		public bool HasUV0;

		public NativeArray<double> ErrArr;

		public NativeArray<int> AttributeIndexArr;

		public NativeHashSet<Triangle> TriangleHashSet1;

		public NativeHashSet<Triangle> TriangleHashSet2;
	}
}
