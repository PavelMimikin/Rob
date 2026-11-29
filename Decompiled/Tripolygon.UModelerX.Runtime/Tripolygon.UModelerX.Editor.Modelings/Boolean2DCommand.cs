using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UMX3rdParty.Clipper2Lib;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings;

[Serializable]
public class Boolean2DCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	private HashSet<int> intersectEdges;

	private List<Boolean2DFace> BooleanFaces;

	private HashSet<int> BooleanFaceIDs;

	private List<Boolean2DFace> ClippingFaces;

	private HashSet<int> ClippingFaceIDs;

	private HashSet<int> AffectFaceIDs;

	private HashSet<int> AffectFaceHoleIDs;

	private HashSet<int> AffectEdgeIDs;

	private HashSet<int> KillVertexIDs;

	private HashSet<int> KillFaceIDs;

	private HashSet<int> KillEdgeIDs;

	private HashSet<int> KillFaceHoleIDs;

	private HashSet<int> IntersectClippingFaces;

	private bool RemoveBooleanFace;

	private Dictionary<int, List<EdgePair>> IntersectEdgeSplitVertices;

	private List<Vector3> NewVertexPoses;

	private int[] NewVertexIDs;

	private int[] NewUVIDs;

	private List<List<int>> NewFaces;

	private List<byte> NewFacesUVChannel;

	private List<int> NewFaceAffectFaceIDs;

	private List<int> BackupFaceIDs;

	private List<(int faceIndex, List<int> vertexList, int affectFaceID)> NewFaceHoles;

	private List<(int faceBackupID, List<int> loopBackupID)> NewAffectFaces;

	private List<(int faceIndex, List<int> loopBackupID)> NewAffectFaceHoles;

	private Dictionary<int, BarycentricCoords> barycentricCoords;

	private Dictionary<(int faceID, int VertexID, int uvChannel), int> UVDictionary;

	private Dictionary<(int faceID, int newVertex, int uvChannel), int> NewUVDictionary;

	private Dictionary<int, HashSet<int>> NewUVChecker;

	private List<Vector2> NewUVs;

	public Dictionary<int, int> TransAffectFaceIDs;

	private Dictionary<int, int> VertexIndexer;

	[SerializeReference]
	public IBoolean2DShelf newFacesCommand;

	[SerializeField]
	public int newFacesIndex;

	[SerializeField]
	public int[] FaceIDs;

	private List<(int faceIndex, Paths64 paths, double area)> createCacheOuter;

	private List<Path64> createCacheInner;

	private Boolean2DData boolean2DData;

	private Paths64 clippingFaces;

	private Paths64 booleanFaces;

	private AABB2D newAABB;

	private PlaneEx planeEx;

	private HashSet<EdEdgeKey> booleanAllEdges;

	private HashSet<EdEdgeKey> booleanRecreateEdges;

	private Dictionary<int, List<(int, int)>> edgeGraph;

	private HashSet<int> backupLoopRadials;

	[field: SerializeField]
	public bool IsGlue { get; set; }

	void IEdMeshShelfExecutor.InitailizeShelf()
	{
	}

	void IEdMeshShelfExecutor.KillElement()
	{
	}

	void IEdMeshShelfExecutor.CreateElement()
	{
	}

	private List<int> ReconstructPath(Dictionary<int, int> parent, int end)
	{
		return null;
	}

	void IEdMeshShelfExecutor.ModifyElement()
	{
	}

	protected override void SetShelfStageClear(EdMeshShelf.ShelfStage inShelfStage)
	{
	}

	public void Assign(bool IsGlue, IBoolean2DShelf newFacesCommand, int newFacesIndex = 0, bool RemoveBooleanFace = false)
	{
	}

	public void Assign(bool IsGlue, int[] faceIDs, bool RemoveBooleanFace = false)
	{
	}

	private bool CollectMergeAndSplitElements()
	{
		return false;
	}

	private void AddIntersectVertex(int clippingEdgeVertexID0, int clippingEdgeVertexID1, int newVertexID)
	{
	}

	private void AddBarycentric(int faceID)
	{
	}

	private void AddAffectFaces(int faceID, HashSet<int> exceptKillVertices)
	{
	}

	private void AddBooleanFaces(Paths64 facesPaths, int affectFaceID, bool isReverse, HashSet<int> exceptKillVertices)
	{
	}

	private int GetAffectFaceIDClippingUVCheck(Paths64 facesPaths, int affectFaceID)
	{
		return 0;
	}

	private void AddFaceUVDictionary(int faceID)
	{
	}

	private void CollectBoolean()
	{
	}

	private void AddNewUVCoord(int faceID, int vertexID, int uvChannel, (Vector3 BarycentricCoords, int positionIndex) barycentricCoord, BarycentricCoords barycentricCoords)
	{
	}

	private Vector2Long GetVertex(int vertexIndex)
	{
		return default;
	}

	private void CollectUVs()
	{
	}

	private void CollectBackup()
	{
	}

	private int GetVertexID(int vertexData)
	{
		return 0;
	}

	private int GetUVID(int faceID, int vertexData, int uvChannel)
	{
		return 0;
	}

	private void CreateBooleanFaces()
	{
	}

	private void GetSplitData(int faceLoopIndex, int backupLoopID, ref EdLoop loop, ref List<int> affectFaceVertex, ref List<(int uvChannel, List<int> uvIDs)> affectFaceUVs)
	{
	}

	private void CreateAffectFaces()
	{
	}
}
