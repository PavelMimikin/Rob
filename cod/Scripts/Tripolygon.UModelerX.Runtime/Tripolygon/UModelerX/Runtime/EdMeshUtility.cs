using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshUtility
	{
		public static List<Vector3> CreateDisk(Vector3 centerPos, float radius, int segmentNum, float angleSnap, PlaneEx plane, Vector3 cursorPos, List<Vector3> outSegments)
		{
			return null;
		}

		private static void CreatePointsOnArc(float radius, Vector2 center, float startRadian, float diffRadian, int segmentCount, out List<Vector2> outPoints)
		{
			outPoints = null;
		}

		public static float CalculateAngle(Vector3 centerPos, Vector3 pos, PlaneEx plane, float angleSnap)
		{
			return 0f;
		}

		public static List<int> FindRingEdges(EdMesh edMesh, int edgeID, List<int> outRingEdgeIDs = null)
		{
			return null;
		}

		public static Vector3 CalculateBottomCenter(UModelerXEditableMesh modelerMesh)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 CalculateTopCenter(UModelerXEditableMesh modelerMesh)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 CalculateCenter(UModelerXEditableMesh modelerMesh)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static AABB CalculateWorldAABB(UModelerXEditableMesh modelerMesh)
		{
			return default(AABB);
		}

		public static AABB CalculateLocalAABBWithSelection(UModelerXEditableMesh modelerMesh, EdElemSelection selection)
		{
			return default(AABB);
		}

		public static void MovePivot(UModelerXEditableMesh modelerMesh, Vector3 targetWorldPivotPos)
		{
		}

		public static void MovePivot(EdMesh edMesh, Matrix4x4 localToWorldMatrix, Vector3 worldPosition, Vector3 targetWorldPivotPos)
		{
		}

		public static void TransformMatrix4X4(EdMesh edMesh, Matrix4x4 applyMatrix4x4)
		{
		}

		public static void TransformVector3(EdMesh edMesh, Vector3 move)
		{
		}

		public static int FindSharedEdge(EdMesh edMesh, int faceID0, int faceID1)
		{
			return 0;
		}

		public static int FindNextLoopEdge(EdMesh edMesh, int edgeID, int vertexID)
		{
			return 0;
		}

		public static void KillLoop(EdMesh edMesh, int loopID)
		{
		}

		public static void KillFace(EdMesh edMesh, int faceID)
		{
		}

		public static void KillOnlyEdge(EdMesh edMesh, int edgeID)
		{
		}

		public static void KillOnlyLoop(EdMesh edMesh, int loopID)
		{
		}

		public static void KillOnlyFace(EdMesh edMesh, int faceID)
		{
		}

		public static void KillHoleInFace(EdMesh edMesh, int faceHoleID)
		{
		}

		public static void KillOnlyHoleInFace(EdMesh edMesh, int faceHoleID)
		{
		}

		public static bool ValidateCheck(EdMesh edMesh)
		{
			return false;
		}

		public static void SplitByFaceNormal(EdMesh edMesh, IEnumerable<int> FaceIDs, float normalAngle, ref List<List<int>> smoothingGroup, ref List<HashSet<int>> notSmoothingFaces)
		{
		}

		public static int[][] UVIslandizeFaces(EdMesh edMesh, IEnumerable<int> inSelectedFaceIDs, int uvChannel)
		{
			return null;
		}

		public static bool ComputeCircumCircleRadiusAndCenter(Vector2 v0, Vector2 v1, Vector2 v2, out float out_radius, out Vector2 out_center)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			out_radius = default(float);
			out_center = default(Vector2);
			return false;
		}

		public static float SquaredDistanceToPoint(Vector2 p0, Vector2 p1, Vector2 point)
		{
			return 0f;
		}

		private static void CreatePointOnArcT(Vector2 start, Vector2 center, float radian, int segmentCnt, out List<Vector2> outPoints)
		{
			outPoints = null;
		}

		public static bool CreateArc(Vector2 first, Vector2 second, Vector2 third, int segment_count, out List<Vector2> outPoints, out Vector2 circum_circle_center)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			outPoints = null;
			circum_circle_center = default(Vector2);
			return false;
		}

		public static Vector3 CalculateVertexNormal(EdMesh inMesh, int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static void GetMultiChannelUVIDs(EdMesh edMesh, List<int> loopIDs, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] List<ValueTuple<int, List<int>>> uvChannelList)
		{
		}
	}
}
