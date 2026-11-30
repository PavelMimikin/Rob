using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests
{
	public static class PlayerTerrainManifoldTest
	{
		private static Vector3[] _localTerrainVerticesData;

		private static bool[] _localTerrainEnabledData;

		private static int[] _localTerrainIndicesData;

		[TupleElementNames(new string[] { "localIndexA", "localIndexB", "localIndexC", "isACB" })]
		private static ValueTuple<int, int, int, bool>[] _trianglesData;

		[TupleElementNames(new string[] { "normal", "dist" })]
		private static ValueTuple<Vector3, float>[] _trianglePlanesData;

		private static bool[] _trianglesUsedData;

		[TupleElementNames(new string[] { "normal", "dist" })]
		private static ValueTuple<Vector3, float>[] _planesData;

		private static bool[] _planesIsContact;

		private static readonly Dictionary<int, List<int>> _planesTriangles;

		private static readonly ManifoldPoint[] _innerManifolds;

		private const float _eps = 0.0001f;

		public const int MaxContactsCount = 8;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<PlayerTerrainManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref PlayerTerrainManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] surfaceTypeData, bool calculateSurfaceTypes, int maxc, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static bool IsPointOnTerrain([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, [In][IsReadOnly] ref Vector3 point, bool isADB, float cellSizeX, float cellSizeZ)
		{
			return false;
		}
	}
}
