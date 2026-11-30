using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class Triangulator
	{
		public const int stereoTriangleLength = 6;

		public static bool Triangulate(EdMesh edMesh, int faceID, int offset, ref int[] stereoTriangles, out int outVertexNum)
		{
			outVertexNum = default(int);
			return false;
		}

		public static void TriangulateNGon(EdMesh edMesh, int faceID, out int[] nGonTriangles)
		{
			nGonTriangles = null;
		}

		public static void TriangulateWithExtraData(EdMesh edMesh, int faceID, int offset, ref int[] stereoTriangles)
		{
		}

		private static int GetLoopID(EdMesh edMesh, int faceID, int vertexID)
		{
			return 0;
		}

		public static bool HasHoles(EdMesh edMesh, int faceID)
		{
			return false;
		}

		private static bool GetQuadTriangluateType(EdMesh edMesh, int[] loopIDs, int offset)
		{
			return false;
		}

		internal static bool IsConvexHull(EdMesh edMesh, Vector3 planeNormal, int[] loopIDs, int offset, int loopCount)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int DecodeRGBA(Color32 color)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int DecodeUInt(int uintIndex)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Color32 EncodeRGBA(uint index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color32);
		}
	}
}
