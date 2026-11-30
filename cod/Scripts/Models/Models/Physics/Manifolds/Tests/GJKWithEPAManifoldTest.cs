using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.EPAData;
using Models.MathUtils.GJKData;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class GJKWithEPAManifoldTest
	{
		private static GJKSimplexData _gjkSimplexData;

		private static EPAResultData _epaResultData;

		private static EPACacheData _epaCacheData;

		private static float3[] _polygon1;

		private static float3[] _polygon2;

		public const int MaxContactsCount = 1;

		public static int Test(Vector3[] polygon1, int polygon1Length, float radius1, Span<float> transformMatrix1, byte surfaceType1, Vector3[] polygon2, int polygon2Length, float radius2, Span<float> transformMatrix2, byte surfaceType2, int gjkMaxIterations, int epaMaxIterations, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}
	}
}
