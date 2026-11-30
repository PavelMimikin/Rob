using System.Runtime.InteropServices;
using UnityEngine;

namespace UMX3rdParty.OpenSubdiv
{
	public class OpenSubdiv
	{
		public enum VtxBoundaryInterpolation
		{
			EdgeOnly = 1,
			EdgeAndCorner = 2
		}

		public enum FVarLinearInterpolation
		{
			None = 0,
			CornersOnly = 1,
			CornersPlus1 = 2,
			CornersPlus2 = 3,
			Boundaries = 4,
			All = 5
		}

		public enum CreasingMethod
		{
			CREASE_UNIFORM = 0,
			CREASE_CHAIKIN = 1
		}

		public enum TriangleSubdivision
		{
			TRI_SUB_CATMARK = 0,
			TRI_SUB_SMOOTH = 1
		}

		public static int SetOption(VtxBoundaryInterpolation interpolation = VtxBoundaryInterpolation.EdgeOnly, FVarLinearInterpolation linearInterpolation = FVarLinearInterpolation.None, CreasingMethod creasing = CreasingMethod.CREASE_UNIFORM, TriangleSubdivision triangleSubdivision = TriangleSubdivision.TRI_SUB_CATMARK)
		{
			return 0;
		}

		[PreserveSig]
		public static extern bool InitOpenCL();

		[PreserveSig]
		public static extern int InitSubdivision(int maxLevel, int numVertices, int numUVs, int numFaces, int[] vertsPerFace, int[] vertFaces, int[] uvFaces, ref int lenVertCount, ref int lenUVCount, ref int lenFacesCount, int subOptions);

		[PreserveSig]
		public static extern void UpdateSubdivisionVertexBuffer(int subdivisionID, Vector3[] verts, Vector2[] uvs, Vector3[] outVertex, Vector2[] outUV);

		[PreserveSig]
		public static extern void UpdateSubdivisionIndexBuffer(int subdivisionID, int[] outVertIndices, int[] outUVIndices, int[] outParentFaces);

		[PreserveSig]
		public static extern void DeleteSubdivision(int subdivisionID);

		[PreserveSig]
		public static extern bool IsEnableOpenCL();

		[PreserveSig]
		public static extern void ReleaseOpenCL();
	}
}
