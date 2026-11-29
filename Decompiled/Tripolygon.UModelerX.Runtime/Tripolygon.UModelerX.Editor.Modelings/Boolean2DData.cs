using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings;

public class Boolean2DData
{
	public Dictionary<int, int> booleanVerticesByVertexID;

	public Dictionary<int, int> MergeVertexIDs;

	public PlaneEx planeEx;

	public EdMeshShelf edMeshShelf;

	public Dictionary<EdgePair, (float edgeSqrtMagitude, List<(int vertexID, float distance)> vertexList)> splitEdgesVertices;

	public Dictionary<int, List<EdgePair>> splitEdgesSearchByVertexID;

	public HashSet<int> clippingFaceVertices;

	public Dictionary<int, Vector2> planeOnVertices;

	public Dictionary<Vector2Long, int> booleanVerticesByPos2D;

	public HashSet<int> planeOnEdges;

	public Dictionary<int, (int v0, int v1)> clippingEdges;

	public int createVertexID;

	public List<(int vertexID, Vector2Long coord)> newVertices;

	public List<int> TransVerticesPairToEdges(List<EdgePair> vertexPairIDs)
	{
		return null;
	}

	public List<EdgePair> TransEdgesToVerticesPair(List<int> edgeIDs)
	{
		return null;
	}

	public Boolean2DData(EdMeshShelf edMeshShelf, PlaneEx plane)
	{
	}

	public Vector2 AddPlaneVertex(int vertexID, out int alreadyVertexID)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		alreadyVertexID = default;
		return default;
	}

	public int AddNewPlaneVertex(int vertexID, Vector2 pos2D)
	{
		return 0;
	}

	public int GetVertexID(int vertexID)
	{
		return 0;
	}

	public Vector2 GetPlanePos(int vertexID)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public bool IsEdgeSplit(int edgeID)
	{
		return false;
	}

	public bool IsEdgeSplit(int vertexID0, int vertexID1)
	{
		return false;
	}

	public bool TryGetEdgeSplit(int vertexID0, int vertexID1, out (float edgeSqrtMagitude, List<(int vertexID, float distance)> vertexList) vertexLists)
	{
		vertexLists = default;
		return false;
	}

	public (float, List<(int, float)>) GetEdgeSplit(int vertexID0, int vertexID1)
	{
		return default;
	}

	public (float, List<(int, float)>) GetEdgeSplit(int vertexID0, int vertexID1, out EdgePair edgePair)
	{
		edgePair = default;
		return default;
	}

	public void SortEdgeSplit()
	{
	}

	public int CreateVertex(Vector2Long coord)
	{
		return 0;
	}

	public void AddEdgeSplit((float edgeSqrtMagitude, List<(int vertexID, float distance)> vertexList) split, Vector2 coordV0, Vector2 splitCoord, int splitVertexID)
	{
	}

	public void Clear()
	{
	}

	public int AddPos(int vertexID, Vector3 pos, out Vector2Long pos2d)
	{
		pos2d = default;
		return 0;
	}

	public int AddPos(int vertexID, Vector2Long pos2d)
	{
		return 0;
	}

	public int GetVertexIDByPos2D(Vector2Long pos2d)
	{
		return 0;
	}

	public int GetIndex(int vertexID)
	{
		return 0;
	}
}
