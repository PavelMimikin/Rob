using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdEdgeHelper
	{
		private readonly EdMesh edMesh;

		private readonly int edgeID;

		public bool IsAlive
		{
			get
			{
				return false;
			}
		}

		public int V0ID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int V1ID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Vector3 V0Pos
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 V1Pos
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public int LoopID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int V0DLNextEdgeID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int V1DLNextEdgeID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int V0DLPrevEdgeID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int V1DLPrevEdgeID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float EdgeLength
		{
			get
			{
				return 0f;
			}
		}

		public Vector3 EdgeNormal
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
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

		public EdEdgeHelper(EdMesh inEdMesh, int inEdgeID)
		{
			edMesh = null;
			edgeID = 0;
		}

		public EdEdge GetEdge()
		{
			return default(EdEdge);
		}

		public bool IsEndEdge()
		{
			return false;
		}

		public bool IsBorder()
		{
			return false;
		}

		public bool IsHoleEdge()
		{
			return false;
		}

		public bool IsSingle()
		{
			return false;
		}

		public bool IsManifold()
		{
			return false;
		}

		public bool IsFlipFaces()
		{
			return false;
		}

		public bool IsPlaneFaces()
		{
			return false;
		}

		public Vector3 MiddlePos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3 GetEdgeNormal(int startVertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3 GetEdgeNormal(HashSet<int> startVertexIDs)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public bool ContainLoop(int searchLoopID)
		{
			return false;
		}

		public int GetAnotherVID(int vID)
		{
			return 0;
		}

		public int GetContainVID(HashSet<int> vertexIDs)
		{
			return 0;
		}

		public Vector3 GetAnotherVertexPosition(int vID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public bool IsVertexInEdge(int vertexID)
		{
			return false;
		}

		public int GetDiskNextEdgeID(int vertexID)
		{
			return 0;
		}

		public void SetDiskNextEdgeID(int vertexID, int nextEdgeID)
		{
		}

		public int GetDiskPrevEdgeID(int vertexID)
		{
			return 0;
		}

		public void SetDiskPrevEdgeID(int vertexID, int prevEdgeID)
		{
		}

		public int GetNextFaceLoopID(int vertexID)
		{
			return 0;
		}

		public int GetPrevFaceLoopID(int vertexID)
		{
			return 0;
		}

		public int GetNextFaceEdgeID(int vertexID)
		{
			return 0;
		}

		public int GetPrevFaceEdgeID(int vertexID)
		{
			return 0;
		}

		public int GetNextFaceID(int vertexID)
		{
			return 0;
		}

		public int GetPrevFaceID(int vertexID)
		{
			return 0;
		}

		public void DeleteDiskEdge(int vertexID)
		{
		}

		public void BuildDiskCycle()
		{
		}

		private void AppendDiskEdge(int vertexID)
		{
		}

		public void GetRadialFaceIDs(out List<int> outFaceIDs)
		{
			outFaceIDs = null;
		}

		public void GetRadialLoopIDs(out List<int> outLoopIDs)
		{
			outLoopIDs = null;
		}

		public int GetRadialFirstLoopIDByVertexID(int vertexID)
		{
			return 0;
		}

		public void FindAllFaceIDs(out HashSet<int> outFaceIDs)
		{
			outFaceIDs = null;
		}

		public void JoinAllFaceIDs(ref HashSet<int> refFaceIDs)
		{
		}

		public void JoinAllFaceAndHoleIDs(ref HashSet<int> refFaceIDs, bool includeHole)
		{
		}

		public void JoinAllLoopIDs(ref HashSet<int> refLoopIDs)
		{
		}

		public int CountConnectedFaces()
		{
			return 0;
		}

		public EEdRenderableFlag GetRenderableFlags()
		{
			return EEdRenderableFlag.None;
		}

		public bool CheckRenderableFlags(EEdRenderableFlag flags)
		{
			return false;
		}

		public bool GetClosestPositionDistance(Vector3 pos, out Vector3 closestPos, out bool betweenEdge)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			closestPos = default(Vector3);
			betweenEdge = default(bool);
			return false;
		}

		public bool IsEqualEdge(EdEdgeHelper edgeHelper)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
