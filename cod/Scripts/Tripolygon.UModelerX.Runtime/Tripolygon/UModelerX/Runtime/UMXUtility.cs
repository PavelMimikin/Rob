using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXUtility
	{
		public enum Intersection
		{
			DontCross = 0,
			DontCrossParallel = 1,
			Cross = 2
		}

		private static Vector3[] ElementalAxes;

		private static string splitPattern;

		private static string[] leftRightStrings;

		public static List<T> RotateList<T>(List<T> list, int newStartIndex, bool clipStartAndEnd)
		{
			return null;
		}

		public static bool AddedCheckAndMerge(List<int> vertexIDs, List<int> uvIDs, List<int> addedVertexIDs, List<int> addedUVIDs)
		{
			return false;
		}

		public static string GetElemString<T>(IEnumerable<T> elems)
		{
			return null;
		}

		public static string GetElemString(IEnumerable elems)
		{
			return null;
		}

		public static string GetElemString(IEnumerable<int> elems, int start, int end)
		{
			return null;
		}

		public static string GetDictionaryString<T, U>(Dictionary<T, U> elems)
		{
			return null;
		}

		public static bool RayhitToVertex(EdMesh edMesh, int vertexID, Ray localRay, Vector3 localCameraPos, float screenSize, out float outT)
		{
			outT = default(float);
			return false;
		}

		public static bool RayhitToEdgeSegment(EdMesh edMesh, int edgeID, Ray ray, out float outDistance, float screenSize, float hitRadius)
		{
			outDistance = default(float);
			return false;
		}

		public static bool RayhitToEdge(EdMesh edMesh, int edgeID, Ray ray, out float outT, float hitRadius = 0.002f)
		{
			outT = default(float);
			return false;
		}

		public static bool RayhitToEdgeAffectCameraDist(Vector3 edgeP0, Vector3 edgeP1, Ray ray, out float outT, float hitRadius = 0.002f)
		{
			outT = default(float);
			return false;
		}

		public static bool RayCylinderIntersection(Vector3 p1, Vector3 p2, Vector3 rayOrigin, Vector3 rayDir, float radius, out float distance, out Vector3 hitPoint)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			distance = default(float);
			hitPoint = default(Vector3);
			return false;
		}

		public static bool RayIntersectsEdge(Vector3 rayOrigin, Vector3 rayDir, Vector3 edgeStart, Vector3 edgeEnd, out float distance)
		{
			distance = default(float);
			return false;
		}

		public static bool RayhitToEdge(Vector3 edgeP0, Vector3 edgeP1, Ray ray, out float outT, float hitRadius = 0.02f)
		{
			outT = default(float);
			return false;
		}

		public static bool RayIntersectsEdgeDouble(Vector3 edgeV0, Vector3 edgeV1, Ray ray, out float distance)
		{
			distance = default(float);
			return false;
		}

		public static bool RayhitToFace(EdMesh edMesh, int faceID, Ray localRay, out float outT)
		{
			outT = default(float);
			return false;
		}

		public static bool RaycastToSphere(Ray ray, Vector3 center, float radius)
		{
			return false;
		}

		public static int FindNearestVertex(Camera camera, Rect viewRect, EdMesh mesh, Ray localRay, out float outT)
		{
			outT = default(float);
			return 0;
		}

		public static int FindNearestEdge(EdMesh edMesh, int faceId, Ray localRay)
		{
			return 0;
		}

		public static int RayhitToFaceEdges(EdMesh edMesh, int faceId, Ray localRay, out float outT, float screenSize)
		{
			outT = default(float);
			return 0;
		}

		public static int RayhitToFaceVertices(EdMesh edMesh, int faceID, Ray localRay, Vector3 localCameraPos, float screenSize, out float outT)
		{
			outT = default(float);
			return 0;
		}

		public static int FindNearestFace(EdMesh edMesh, Ray localRay, out float outT)
		{
			outT = default(float);
			return 0;
		}

		public static int FindNearestFace(EdMesh edMesh, int[] nearstFaceIDs, Ray localRay, out float outT)
		{
			outT = default(float);
			return 0;
		}

		public static int FindNearestFace(EdMesh edMesh, PlaneEx plane, Ray localRay, out float outT)
		{
			outT = default(float);
			return 0;
		}

		public static Ray ToLocalRay(Ray worldRay)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Ray);
		}

		public static bool AreCoplanar(Vector3 edge0V0, Vector3 edge0V1, Vector3 edge1V0, Vector3 edge10V1, float epsilon = 1E-05f)
		{
			return false;
		}

		public static Intersection GetIntersection(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2, out Vector2 intersection, out float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			intersection = default(Vector2);
			t = default(float);
			return Intersection.DontCross;
		}

		public static float GetAdaptedVertexSize(Camera camera, Vector3 worldPos)
		{
			return 0f;
		}

		public static float GetScreenSize(Camera camera)
		{
			return 0f;
		}

		public static Vector2 LocalPosToCameraPos(Camera camera, Vector3 localPos)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 TransformUV(Vector2 uv, FaceUVParam faceUVParam, Vector2 uvCenter)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 CalculateTexCoords(Vector3 pos, Vector3 normal)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector3 CalculateFaceCenterPos(EdMesh edMesh, int faceID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static void CalculateTextureBasis(Vector3 normal, out Vector3 basisU, out Vector3 basisV)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			basisU = default(Vector3);
			basisV = default(Vector3);
		}

		public static void CalcTextureAxis(Vector3 normal, out Vector3 xv, out Vector3 yv)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			xv = default(Vector3);
			yv = default(Vector3);
		}

		public static List<int> FindSharedFaceIDsFromTwoVertices(EdMesh edMesh, int vertex0ID, int vertex1ID)
		{
			return null;
		}

		public static int FindSharedFaceIDFromTwoEdges(EdMesh edMesh, int edge0ID, int edge1ID)
		{
			return 0;
		}

		public static bool IsPointLocatedOnEdge(EdMesh edMesh, Vector3 point, int edgeID)
		{
			return false;
		}

		public static List<string> SplitWords(string input)
		{
			return null;
		}

		public static List<string> DifferenceWords(string inputA, string inputB)
		{
			return null;
		}

		public static bool MirrorBone(string inputA, string inputB)
		{
			return false;
		}

		public static Mesh CloneMesh(Mesh sourceMesh)
		{
			return null;
		}
	}
}
