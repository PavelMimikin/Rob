using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class SplitEdgeCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	public List<RecreateFaceData> OriginalFaceDatas;

	public Dictionary<EdUVEdgeKey, Vector2> NewUVs;

	[field: SerializeField]
	public int EdgeID { get; set; }

	[field: SerializeField]
	public Vector3 NewPos
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public List<int> OriginalFaceIDs { get; set; }

	[field: SerializeField]
	public List<int> OnlyEdgesVertexIDs { get; set; }

	[field: SerializeField]
	public int NewVertexID { get; private set; }

	[field: SerializeField]
	public List<int> NewUVIDs { get; set; }

	[field: SerializeField]
	public List<int> NewFaceIDs { get; set; }

	void IEdMeshShelfExecutor.InitailizeShelf()
	{
	}

	void IEdMeshShelfExecutor.KillElement()
	{
	}

	void IEdMeshShelfExecutor.CreateElement()
	{
	}

	void IEdMeshShelfExecutor.ModifyElement()
	{
	}

	private void InitailizeShelf()
	{
	}

	private void KillElement()
	{
	}

	private void CreateElement()
	{
	}

	public int GetNewFaceID(int originalFaceID)
	{
		return 0;
	}

	public SplitEdgeCommand()
	{
	}

	public SplitEdgeCommand(int inEdgeID, Vector3 inNewPos)
	{
	}
}
