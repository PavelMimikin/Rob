using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdVertexHelper
	{
		private readonly EdMesh edMesh;

		private readonly int vertexID;

		public bool IsAlive
		{
			get
			{
				return false;
			}
		}

		public Vector3 Pos
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public int EdgeID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public BoneWeight BoneWeight
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(BoneWeight);
			}
			set
			{
			}
		}

		public Color Color
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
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

		public EdVertexHelper(EdMesh inEdMesh, int inVertrexID)
		{
			edMesh = null;
			vertexID = 0;
		}

		public EdVertex GetVertex()
		{
			return default(EdVertex);
		}

		public bool IsSingle()
		{
			return false;
		}

		public int GetOnlyEdgeCount()
		{
			return 0;
		}

		public bool IsBorder()
		{
			return false;
		}

		public bool IsBoneWeightsEnabled()
		{
			return false;
		}

		public bool IsColorEnabled()
		{
			return false;
		}

		public int FindEdgeID(int anotherVertexID)
		{
			return 0;
		}

		public void FindAllEdgeIDs(out List<int> outEdgeIDs)
		{
			outEdgeIDs = null;
		}

		public void CollectAllEdgeIDs(ref HashSet<int> outEdgeIDs, bool IsEdgeOnly)
		{
		}

		public void CollectAllEdgeIDs(ref HashSet<int> outEdgeIDs)
		{
		}

		public void CollectAllVertexIDs(ref HashSet<int> refEdgeIDs)
		{
		}

		public void FindAllFaceIDs(out HashSet<int> outFaceIDs, bool includeHoleLoop = true)
		{
			outFaceIDs = null;
		}

		public void CollectAllFaceIDs(ref HashSet<int> outFaceIDs, bool includeHoleLoop = true)
		{
		}

		public void CollectAllFaceExceptHoleLoopIDs(ref HashSet<int> outFaceIDs)
		{
		}

		public void CollectAllFaceHoleIDs(ref HashSet<int> outFaceHoleIDs)
		{
		}

		public void UpdateLoopPosNormalUV()
		{
		}

		public Vector3 GetVertexNormal()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3 GetVertexScaledNormal()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public int CountConnectedEdges()
		{
			return 0;
		}

		public int CountConnectedFaces()
		{
			return 0;
		}

		public HashSet<int> FindAllUVs(int matID = -1)
		{
			return null;
		}

		public void FindAllUVs(ref HashSet<int> uvIDs, int uvChannel, int matID = -1)
		{
		}

		public void InheritVertex(EdVertexHelper parentVertex)
		{
		}

		public void SetRenderableFlags(EEdRenderableFlag flags)
		{
		}

		public EEdRenderableFlag GetRenderableFlags()
		{
			return EEdRenderableFlag.None;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
