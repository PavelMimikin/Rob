using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct BackupEdEdgeBackupHelper
	{
		public EdMeshShelf edMeshShelf;

		public EdMesh edMesh;

		public EdMeshBackup edMeshShelfBackup;

		public int edgeID;

		public EdEdge edge;

		public int V0ID
		{
			get
			{
				return 0;
			}
		}

		public int V1ID
		{
			get
			{
				return 0;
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
		}

		public int V0DLNextEdgeID
		{
			get
			{
				return 0;
			}
		}

		public int V1DLNextEdgeID
		{
			get
			{
				return 0;
			}
		}

		public int V0DLPrevEdgeID
		{
			get
			{
				return 0;
			}
		}

		public int V1DLPrevEdgeID
		{
			get
			{
				return 0;
			}
		}

		public EdMeshBackup GetEdMeshBackup()
		{
			return null;
		}

		public int GetID()
		{
			return 0;
		}

		public BackupEdEdgeBackupHelper(EdMeshShelf inEdMeshShelf, int inEdgeID)
		{
			edMeshShelf = null;
			edMesh = null;
			edMeshShelfBackup = null;
			edgeID = 0;
			edge = default(EdEdge);
		}

		public EdEdge GetEdge()
		{
			return default(EdEdge);
		}

		public bool IsBorder()
		{
			return false;
		}

		public bool IsSingle()
		{
			return false;
		}

		public int GetAnotherVID(int vID)
		{
			return 0;
		}

		public Vector3 GetAnotherVertexPosition(int vID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public int GetRadialFirstLoopIDByVertexID(int vertexID)
		{
			return 0;
		}
	}
}
