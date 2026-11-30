using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Either;
using Framework.Core.Unit;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Assertion
{
	public static class HullAssertionExtension
	{
		public static IEither<string, Unit> ValidateQuickHull(HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullCountsValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullCapacitiesValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullNumericalValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullSameVertexValidation([In][IsReadOnly] ref HullShapeData hull, float sameVertexDistanceSqrEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullVerticesLineCombination([In][IsReadOnly] ref HullShapeData hull, float vertexOnLineDistanceSqrEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullVolumeValidation([In][IsReadOnly] ref HullShapeData hull, float vertexOnPlaneDistanceEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullPointersValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullEdgesTwinsPatternValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullNormalsValidation([In][IsReadOnly] ref HullShapeData hull, float planeNormalLengthEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullFaceLoopsValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullVerticesOnFacePlanesValidation([In][IsReadOnly] ref HullShapeData hull, float vertexOnPlaneDistanceEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullVerticesNormalValidation([In][IsReadOnly] ref HullShapeData hull, float sameNormalDot)
		{
			return null;
		}

		private static IEither<string, Unit> HullCoplanarFacesValidation([In][IsReadOnly] ref HullShapeData hull, float vertexOnPlaneDistanceEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullEdgesIsCrossProductOfAdjFaceNormalsValidation([In][IsReadOnly] ref HullShapeData hull, float sameNormalDot)
		{
			return null;
		}

		private static IEither<string, Unit> HullConvexFacesValidation([In][IsReadOnly] ref HullShapeData hull, float faceConvexityDotEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullFreeVerticesValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullFaceMaxVertexCountValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullSingleEdgeBetweenFacesValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static IEither<string, Unit> HullConvexEdgesValidation([In][IsReadOnly] ref HullShapeData hull, float convexEdgeDotEps)
		{
			return null;
		}

		private static IEither<string, Unit> HullBoundingBoxValidation([In][IsReadOnly] ref HullShapeData hull)
		{
			return null;
		}

		private static bool IntRangeValidation(int value, int min, int max)
		{
			return false;
		}

		private static bool ArrayCapacityValidation<T>([In][IsReadOnly] ref NativeArray<T> array, int capacity) where T : struct
		{
			return false;
		}

		private static bool VectorNumericalValidation([In][IsReadOnly] ref float3 vector)
		{
			return false;
		}

		private static bool FloatValidation(float value)
		{
			return false;
		}
	}
}
