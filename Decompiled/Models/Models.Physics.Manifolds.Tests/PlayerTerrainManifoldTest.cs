using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests;

public static class PlayerTerrainManifoldTest
{
	private static Vector3[] _localTerrainVerticesData;

	private static bool[] _localTerrainEnabledData;

	private static int[] _localTerrainIndicesData;

	private static (int localIndexA, int localIndexB, int localIndexC, bool isACB)[] _trianglesData;

	private static (Vector3 normal, float dist)[] _trianglePlanesData;

	private static bool[] _trianglesUsedData;

	private static (Vector3 normal, float dist)[] _planesData;

	private static bool[] _planesIsContact;

	private static readonly Dictionary<int, List<int>> _planesTriangles;

	private static readonly ManifoldPoint[] _innerManifolds;

	private const float _eps = 0.0001f;

	public const int MaxContactsCount = 8;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<PlayerTerrainManifoldTestInput> TestDelegate;

	private static int Test(in PlayerTerrainManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] surfaceTypeData, bool calculateSurfaceTypes, int maxc, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static bool IsPointOnTerrain(in Vector3 a, in Vector3 b, in Vector3 c, in Vector3 point, bool isADB, float cellSizeX, float cellSizeZ)
	{
		return false;
	}
}
