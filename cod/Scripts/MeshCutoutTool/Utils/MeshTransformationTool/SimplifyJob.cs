using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.MeshTransformationTool
{
	[BurstCompile]
	internal struct SimplifyJob : IJob
	{
		private const int UVChannelCount = 8;

		private const int TriangleEdgeCount = 3;

		private const int TriangleVertexCount = 3;

		private const double DenomEpilson = 1E-08;

		public MeshData Source;

		public MeshData Destination;

		public NativeArray<VertexAttributeDescriptor> Attributes;

		public SimplificationOptions SimplificationOptions;

		public int UvMask;

		public float Quality;

		private void AddSubMeshTriangles(ref Container container, NativeArray<NativeArray<int>> triangles)
		{
		}

		private MeshIndices GetAllTriangleIndices(ref Container container, IndexFormat indexFormat, NativeArray<Submesh> submeshDescriptions, out int indexCount)
		{
			indexCount = default(int);
			return default(MeshIndices);
		}

		private void CalculateSubMeshOffsets(ref Container container)
		{
		}

		private Container CreateContainers()
		{
			return default(Container);
		}

		public void Execute()
		{
		}

		private void SimplifyMesh(ref Container container)
		{
		}

		private void CompactMesh(ref Container container)
		{
		}

		private void UpdateMesh(ref Container container, int iteration)
		{
		}

		private double CalculateError(ref Container container, ref Vertex vert0, ref Vertex vert1, out Vector3d result)
		{
			result = default(Vector3d);
			return 0.0;
		}

		private void UpdateReferences(ref Container container)
		{
		}

		private void RemoveVertexPass(ref Container container, int startTrisCount, int targetTrisCount, double threshold, NativeList<bool> deleted0, NativeList<bool> deleted1, ref int deletedTris)
		{
		}

		private void UpdateTriangles(ref Container container, int i0, int ia0, ref Vertex v, NativeList<bool> deleted, ref int deletedTriangles)
		{
		}

		private void InterpolateVertexAttributes(ref Container container, int dst, int i0, int i1, int i2, ref Vector3 barycentricCoord)
		{
		}

		private static Vector4 NormalizeTangent(Vector4 tangent)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}

		[IsReadOnly]
		private bool IsUsedUv(int channel)
		{
			return false;
		}

		private static void CalculateBarycentricCoords(ref Vector3d point, ref Vector3d a, ref Vector3d b, ref Vector3d c, out Vector3 result)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			result = default(Vector3);
		}

		private bool Flipped(ref Container container, ref Vector3d p, int i0, int i1, ref Vertex v0, NativeList<bool> deleted)
		{
			return false;
		}

		private bool AreUVsTheSame([In][IsReadOnly] ref Container container, int channel, int indexA, int indexB)
		{
			return false;
		}

		private static double VertexError([In][IsReadOnly] ref SymmetricMatrix q, double x, double y, double z)
		{
			return 0.0;
		}

		private double CurvatureError(ref Container container, [In][IsReadOnly] ref Vertex vert0, [In][IsReadOnly] ref Vertex vert1)
		{
			return 0.0;
		}

		private void GetTrianglesContainingVertex([In][IsReadOnly] ref Container container, [In][IsReadOnly] ref Vertex vert, NativeHashSet<Triangle> tris)
		{
		}

		private void GetTrianglesContainingBothVertices(ref Container container, [In][IsReadOnly] ref Vertex vert0, [In][IsReadOnly] ref Vertex vert1, NativeHashSet<Triangle> tris)
		{
		}

		private void FinishMesh(ref Container container)
		{
		}

		private static NativeArray<Submesh> GetSubMeshIndices(ref Container container, out IndexFormat indexFormat)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			indexFormat = default(IndexFormat);
			return default(NativeArray<Submesh>);
		}

		private static void GetIndexMinMax([In][IsReadOnly] ref Container container, int startOffset, int length, out int minIndex, out int maxIndex)
		{
			minIndex = default(int);
			maxIndex = default(int);
		}
	}
}
