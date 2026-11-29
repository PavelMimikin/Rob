using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public struct BackupEdLoopBackupHelper
{
	public EdMeshShelf edMeshShelf = null;

	public EdMesh edMesh = null;

	public EdMeshBackup edMeshShelfBackup = null;

	public int loopID = 0;

	public EdLoop loop = default;

	public int VertexID => 0;

	public Vector3 VertexPos
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public int EdgeID => 0;

	public int FaceID => 0;

	public int FaceHoleID => 0;

	public int RadialPrevID => 0;

	public int RadialNextID => 0;

	public int LoopPrevID => 0;

	public int LoopNextID => 0;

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
	}

	public void SetLoopID(int inLoopID)
	{
	}

	public Vector2 GetUV(int uvChannel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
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
		return default;
	}

	public int GetNextLoopVertexID()
	{
		return 0;
	}

	public Vector3 GetNextLoopVertexPos()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public int GetPrevLoopUVID(int uvChannel)
	{
		return 0;
	}

	public Vector2 GetPrevLoopUV(int uvChannel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public int GetNextLoopUVID(int uvChannel)
	{
		return 0;
	}

	public Vector2 GetNextLoopUV(int uvChannel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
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
