using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.EPAData;
using Models.MathUtils.GJKData;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class CapsuleHullManifoldTest
	{
		private const int _gjkMaxIterationsCount = 20;

		private const int _epaMaxIterationsCount = 20;

		private static GJKSimplexData _gjkSimplexData;

		private static EPAResultData _epaResultData;

		private static EPACacheData _epaCacheData;

		private static float3[] _polygon1;

		private static float3[] _polygon2;

		private static float3[] _localPolygon1;

		private static float3[] _clippingPolygonCache;

		public const int MaxContactsCount = 2;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<CapsuleHullManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref CapsuleHullManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, int maxContactsCount, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static int CapsuleHullTest([In][IsReadOnly] ref float4x4 transformMatrix1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, int maxContactsCount, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds, [In][IsReadOnly] ref Span<float3> polygon1Cache, [In][IsReadOnly] ref Span<float3> polygon2Cache, [In][IsReadOnly] ref Span<float3> localPolygon1Cache, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, ref GJKSimplexData gjkSimplexData, ref EPAResultData epaResultData, ref EPACacheData epaCacheData)
		{
			return 0;
		}
	}
}
