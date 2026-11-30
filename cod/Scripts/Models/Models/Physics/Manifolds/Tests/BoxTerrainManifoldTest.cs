using System;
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
	public static class BoxTerrainManifoldTest
	{
		public const int MaxContactsCount = 24;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<BoxTerrainManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref BoxTerrainManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, bool calculateSurfaceTypes, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}
	}
}
