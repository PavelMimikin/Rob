using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public struct BackupEdEdgeBackupHelper
{
	public EdMeshShelf edMeshShelf = null;

	public EdMesh edMesh = null;

	public EdMeshBackup edMeshShelfBackup = null;

	public int edgeID = 0;

	public EdEdge edge = default;

	public int V0ID => 0;

	public int V1ID => 0;

	public Vector3 V0Pos
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector3 V1Pos
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public int LoopID => 0;

	public int V0DLNextEdgeID => 0;

	public int V1DLNextEdgeID => 0;

	public int V0DLPrevEdgeID => 0;

	public int V1DLPrevEdgeID => 0;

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
	}

	public EdEdge GetEdge()
	{
		return default;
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
		return default;
	}

	public int GetRadialFirstLoopIDByVertexID(int vertexID)
	{
		return 0;
	}
}
