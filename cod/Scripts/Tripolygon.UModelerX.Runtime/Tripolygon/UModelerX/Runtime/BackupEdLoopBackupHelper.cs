using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct BackupEdLoopBackupHelper
	{
		public EdMeshShelf edMeshShelf;

		public EdMesh edMesh;

		public EdMeshBackup edMeshShelfBackup;

		public int loopID;

		public EdLoop loop;

		public int VertexID
		{
			get
			{
				return 0;
			}
		}

		public Vector3 VertexPos
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public int EdgeID
		{
			get
			{
				return 0;
			}
		}

		public int FaceID
		{
			get
			{
				return 0;
			}
		}

		public int FaceHoleID
		{
			get
			{
				return 0;
			}
		}

		public int RadialPrevID
		{
			get
			{
				return 0;
			}
		}

		public int RadialNextID
		{
			get
			{
				return 0;
			}
		}

		public int LoopPrevID
		{
			get
			{
				return 0;
			}
		}

		public int LoopNextID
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

		public BackupEdLoopBackupHelper(EdMeshShelf inEdMeshShelf, int inLoopID)
		{
			edMeshShelf = null;
			edMesh = null;
			edMeshShelfBackup = null;
			loopID = 0;
			loop = default(EdLoop);
		}

		public void SetLoopID(int inLoopID)
		{
		}

		public Vector2 GetUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public int GetUVID(int uvChannel)
		{
			return 0;
		}

		public int GetPrevLoopVertexID()
		{
			return 0;
		}

		public Vector3 GetPrevLoopVertexPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public int GetNextLoopVertexID()
		{
			return 0;
		}

		public Vector3 GetNextLoopVertexPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public int GetPrevLoopUVID(int uvChannel)
		{
			return 0;
		}

		public Vector2 GetPrevLoopUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public int GetNextLoopUVID(int uvChannel)
		{
			return 0;
		}

		public Vector2 GetNextLoopUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		internal byte GetUnwrappedChannel()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
