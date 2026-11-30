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
	public static class BoxBoxManifoldTest
	{
		private static readonly float[] _position1;

		private static readonly float[] _rotation1;

		private static readonly float[] _size1;

		private static readonly float[] _position2;

		private static readonly float[] _rotation2;

		private static readonly float[] _size2;

		private static readonly float[] _p;

		private static readonly float[] _pp;

		private static readonly float[] _A;

		private static readonly float[] _B;

		private static readonly float[] _R;

		private static readonly float[] _normalC;

		private static readonly float[] _pa;

		private static readonly float[] _pb;

		private static readonly float[] _ua;

		private static readonly float[] _ub;

		private static readonly float[] _offsetA;

		private static readonly float[] _offsetB;

		private static readonly float[] _localA;

		private static readonly float[] _localB;

		private static readonly float[] _contactNormal;

		private static readonly float[] _normal2;

		private static readonly float[] _nr;

		private static readonly float[] _anr;

		private static readonly float[] _center;

		private static readonly float[] _quad;

		private static readonly float[] _rect;

		private static readonly float[] _buffer;

		private static readonly float[] _ret;

		private static readonly float[] _point;

		private static readonly float[] _depth;

		private static readonly float[] _pointInWorld;

		private static readonly float[] _angles;

		private static readonly int[] _avail;

		private static readonly int[] _iret;

		private const float _closestLineEps = 1E-06f;

		public const int MaxContactsCount = 4;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<BoxBoxManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref BoxBoxManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin2, int maxc, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static int BoxBoxCollision(float[] position1, float[] rotation1, float[] size1, byte surfaceType1, float[] position2, float[] rotation2, float[] size2, byte surfaceType2, int maxc, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static void AddContactPoint([In][IsReadOnly] ref Vector3 normalOnBInWorld, [In][IsReadOnly] ref Vector3 pointInWorld, float depth, float[] position1, float[] rotation1, byte surfaceType1, float[] position2, float[] rotation2, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds, int manifoldPointIndex)
		{
		}

		private static bool SeparatingAxisTest1(float expr1, float expr2, int code, ref float smallestDepth, ref int smallestDepthCode, ref bool smallestDepthInvertNormal)
		{
			return false;
		}

		private static bool SeparatingAxisTest2(float expr1, float expr2, int code, float n1, float n2, float n3, float[] normalC, ref float smallestDepth, ref int smallestDepthCode, ref bool smallestDepthInvertNormal)
		{
			return false;
		}

		private static int IntersectRectQuad2d(float[] h, float[] p, float[] ret)
		{
			return 0;
		}

		private static void CullPoints2(int n, float[] p, int m, int i0, int[] iret)
		{
		}

		private static void CreateRotationMatrixByQuaternion([In][IsReadOnly] ref Quaternion orientation, float[] rotationMatrix)
		{
		}

		private static void DotWithMatrix3x3Columns(float[] vector, float[] matrix, float[] result)
		{
		}

		private static float DotWithMatrix3x3Column(float[] vector, float[] matrix, int columnIndex)
		{
			return 0f;
		}

		private static void DiffRotation(float[] from, float[] to, float[] result)
		{
		}

		private static void GetMatrix3x3Column(float[] matrix, int columnIndex, float[] result)
		{
		}

		private static void DotWithMatrix3x3Rows(float[] vector, float[] matrix, float[] result)
		{
		}

		private static float DotWithMatrix3x3Row(float[] vector, float[] matrix, int rowIndex)
		{
			return 0f;
		}

		private static float DotMatrixColumnWithMatrixColumn(float[] matrix1, int columnIndex1, float[] matrix2, int columnIndex2)
		{
			return 0f;
		}
	}
}
