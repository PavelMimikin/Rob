using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class DetachCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	public Dictionary<int, int> VertexRemakeMatch;

	public Dictionary<int, Vector3> VertexPositions;

	public Dictionary<int, Color> VertexColors;

	public Dictionary<int, BoneWeight> VertexBoneWeights;

	public Dictionary<int, int> UVRemakeMatch;

	public Dictionary<int, int> UVsVertexIDs;

	public Dictionary<int, Vector2> UVCoords;

	public HashSet<int> AllOriginalEdges;

	public HashSet<int> AllOriginalVertices;

	[field: SerializeField]
	public int[] FaceIDs { get; set; }

	public Dictionary<int, (List<int> vertexIDs, List<(int uvChannel, List<int> uvIDs)> multiUVs)> FaceLoopVertexUVIDs { get; set; }

	public Dictionary<int, List<(List<int> vertexIDs, List<(int uvChannel, List<int> uvIDs)> multiUVs)>> FaceHoleLoopVertexIDs { get; set; }

	[field: SerializeField]
	public List<int> DetachedFaceIDs { get; set; }

	[field: SerializeField]
	public List<int> DetachedFaceHoleIDs { get; set; }

	public void Assign(IEnumerable<int> inFaceIDs)
	{
	}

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

	protected virtual void InitailizeShelf()
	{
	}

	protected virtual void KillElement()
	{
	}

	protected virtual void CreateElement()
	{
	}

	protected virtual void ModifyElement()
	{
	}
}
