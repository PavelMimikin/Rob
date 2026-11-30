using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdFaceHelper
	{
		public EdMesh edMesh;

		public int faceID;

		public bool IsAlive
		{
			get
			{
				return false;
			}
		}

		[Obsolete("멀티UV 이전 코드. GetUnwrappedChannel() 로 변경합니다.")]
		public bool IsUnwrapped
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public byte UnwrappedChannel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[Obsolete("멀티UV 이전 코드")]
		public int UVIslandID
		{
			get
			{
				return 0;
			}
		}

		public int EntryLoopID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int EntryHoleID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int LastHoleID
		{
			get
			{
				return 0;
			}
		}

		public AABB BoundBox
		{
			get
			{
				return default(AABB);
			}
		}

		public PlaneEx Plane
		{
			get
			{
				return default(PlaneEx);
			}
		}

		public int VertexNum
		{
			get
			{
				return 0;
			}
		}

		public int MatID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int SmoothingGroup
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsFlat
		{
			get
			{
				return false;
			}
		}

		public bool IsConvexHull
		{
			get
			{
				return false;
			}
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public int GetID()
		{
			return 0;
		}

		public EdFaceHelper(EdMesh inEdMesh, int inFaceID)
		{
			edMesh = null;
			faceID = 0;
		}

		public void SetHelper(EdMesh inEdMesh, int inFaceID)
		{
		}

		public bool GetUnwrappedChannel(int uvChannel)
		{
			return false;
		}

		public void SetUnwrappedChannel(int uvChannel, bool isUnwrapped)
		{
		}

		public int GetUVIslandID(int uvChannel)
		{
			return 0;
		}

		public EdFace GetFace()
		{
			return default(EdFace);
		}

		public Vector3 AveragePos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector2 AverageUV()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void UpdatePlane()
		{
		}

		public void InheritFace(EdFaceHelper parentFace, InheritFaceOptions options)
		{
		}

		private void InheritFace_EdegTurnExtraData(EdFaceHelper parentFace, InheritFaceOptions options)
		{
		}

		public void Flip()
		{
		}

		public bool FindClosestEdge(Vector3 pos, out int outClosestEdgeID, out Vector3 outPosOnEdge)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			outClosestEdgeID = default(int);
			outPosOnEdge = default(Vector3);
			return false;
		}

		public static float GetClosestEdgeDistance(Vector3 pos, List<Vector3> edges, out int outClosestIndex, out Vector3 outPosOnEdge)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			outClosestIndex = default(int);
			outPosOnEdge = default(Vector3);
			return 0f;
		}

		public float GetClosestLoopDistance(Vector3 pos, out int outClosestLoopID, out Vector3 outPosOnEdge)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			outClosestLoopID = default(int);
			outPosOnEdge = default(Vector3);
			return 0f;
		}

		public bool IsPosInside(Vector3 pos)
		{
			return false;
		}

		public bool IsUVInside(Vector2[] faceUVs, Vector2 uv)
		{
			return false;
		}

		public bool IsUVInside(Vector2 uv)
		{
			return false;
		}

		public Vector2 GetUVWithInsidePoint(Vector3 pos)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static float VectorAngle3D(Vector3 a, Vector3 b, Vector3 normal)
		{
			return 0f;
		}

		public bool ContainsEdge(Vector3 edgeP0, Vector3 edgeP1)
		{
			return false;
		}

		public bool ContainsEdge(int vertex0ID, int vertex1ID)
		{
			return false;
		}

		public bool Rayhit(Ray localRay, out float outT)
		{
			outT = default(float);
			return false;
		}

		public Vector3 ClosestPointOnFace(Vector3 pos)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void GatherAllVerticesAdjacentFaceIDs(out HashSet<int> outFaceIDs)
		{
			outFaceIDs = null;
		}

		public void GatherAllEdgesAdjacentFaceIDs(out HashSet<int> outFaceIDs, bool includeHole = true)
		{
			outFaceIDs = null;
		}

		public void JoinAllEdgesAdjacentFaceIDs(ref HashSet<int> outFaceIDs, bool excludeThis)
		{
		}

		public void GatherHalfFaceElements(int vertex0ID, int vertex1ID, out List<int> outVertexIDs, out List<int> outLoopIDs, out List<int> outUVIDs, int uvChannel = 0)
		{
			outVertexIDs = null;
			outLoopIDs = null;
			outUVIDs = null;
		}

		public void GatherHalfFaceElementsMultiUV(int vertex0ID, int vertex1ID, out List<int> outVertexIDs, out List<int> outLoopIDs, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] out List<ValueTuple<int, List<int>>> inMultiUVIDs)
		{
			outVertexIDs = null;
			outLoopIDs = null;
			inMultiUVIDs = null;
		}

		public int[] GetUVList(int uvChannel)
		{
			return null;
		}

		public int[] GetLoopList()
		{
			return null;
		}

		[Obsolete("너무느림. 파편화")]
		public int[] GetAllLoopList()
		{
			return null;
		}

		public int[] GetVertexList()
		{
			return null;
		}

		public List<List<ValueTuple<int, Vector3, Vector2>>> GetLoopsLists()
		{
			return null;
		}

		public void GetVertexList(List<int> faceVertexIDs)
		{
		}

		public void GetUVList(int uvChannel, List<int> faceUVIDs)
		{
		}

		public void CollectAllEdgeIDs(ref List<int> faceEdgeIDs)
		{
		}

		public void CollectAllEdgeIDs(ref HashSet<int> faceEdgeIDs)
		{
		}

		public void CollectAllEdgeIDs(ref HashSet<int> faceEdgeIDs, bool includeOuter, bool includeHole)
		{
		}

		public void CollectAllLoopIDs(ref List<int> faceLoops)
		{
		}

		public int FindLoopByEdgeID(int edgeID)
		{
			return 0;
		}

		public bool IsVerticesCrossing(int crossV0ID, int crossV1ID)
		{
			return false;
		}

		public float CalculateArea()
		{
			return 0f;
		}

		public float GetSignedUVArea(int uvChannel)
		{
			return 0f;
		}

		public int FindOppositeEdge(int edgeID)
		{
			return 0;
		}

		public void InvalidateCache()
		{
		}

		public void UpdateLoopPosNormalUV()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
