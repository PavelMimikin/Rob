using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class MergeVertexCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	public HashSet<int> KillOnlyEdgesAnotherVertexIDs;

	public HashSet<int> KillEdges;

	public HashSet<int> KillUVs;

	private Dictionary<(int faceID, int channel), int> FaceChannelToNewUVID;

	private Dictionary<(int faceID, int channel), int> FaceChannelToKeepUVID;

	private Dictionary<(int faceID, int channel), HashSet<int>> FaceChannelToUVIDGroup;

	public Dictionary<int, (List<int> vertices, List<int> loopIDs, List<(int uvChannel, List<int> uvIDs)> channelUVIDs)> FaceLoopVertexUVIDs { get; set; }

	[field: SerializeField]
	public List<int> VertexIDList { get; set; }

	[field: SerializeField]
	public Vector3 TargetPosition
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

	public Dictionary<HashSet<int>, Vector2> NewUVs { get; set; }

	[field: SerializeField]
	public int CreatedVertexID { get; private set; }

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

	private bool AreLoopsConsecutive(List<int> killLoopIDs, List<int> allLoopIDs)
	{
		return false;
	}

	private List<(int, int)> GetKillLoopGroups(List<int> killLoopIDs, List<int> allLoopIDs)
	{
		return null;
	}

	private int GetNextLoopID(int loopID)
	{
		return 0;
	}

	public MergeVertexCommand()
	{
	}

	public MergeVertexCommand(List<int> inVertexIDList, Vector3 inPosition)
	{
	}
}
