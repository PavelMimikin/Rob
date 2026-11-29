using Framework.Core.Either;
using Framework.Core.Unit;
using Models.Physics.Shapes.Data.Hull;
using Unity.Collections;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Assertion;

public static class HullAssertionExtension
{
	public static IEither<string, Unit> ValidateQuickHull(HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullCountsValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullCapacitiesValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullNumericalValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullSameVertexValidation(in HullShapeData hull, float sameVertexDistanceSqrEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullVerticesLineCombination(in HullShapeData hull, float vertexOnLineDistanceSqrEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullVolumeValidation(in HullShapeData hull, float vertexOnPlaneDistanceEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullPointersValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullEdgesTwinsPatternValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullNormalsValidation(in HullShapeData hull, float planeNormalLengthEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullFaceLoopsValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullVerticesOnFacePlanesValidation(in HullShapeData hull, float vertexOnPlaneDistanceEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullVerticesNormalValidation(in HullShapeData hull, float sameNormalDot)
	{
		return null;
	}

	private static IEither<string, Unit> HullCoplanarFacesValidation(in HullShapeData hull, float vertexOnPlaneDistanceEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullEdgesIsCrossProductOfAdjFaceNormalsValidation(in HullShapeData hull, float sameNormalDot)
	{
		return null;
	}

	private static IEither<string, Unit> HullConvexFacesValidation(in HullShapeData hull, float faceConvexityDotEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullFreeVerticesValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullFaceMaxVertexCountValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullSingleEdgeBetweenFacesValidation(in HullShapeData hull)
	{
		return null;
	}

	private static IEither<string, Unit> HullConvexEdgesValidation(in HullShapeData hull, float convexEdgeDotEps)
	{
		return null;
	}

	private static IEither<string, Unit> HullBoundingBoxValidation(in HullShapeData hull)
	{
		return null;
	}

	private static bool IntRangeValidation(int value, int min, int max)
	{
		return false;
	}

	private static bool ArrayCapacityValidation<T>(in NativeArray<T> array, int capacity) where T : struct
	{
		return false;
	}

	private static bool VectorNumericalValidation(in float3 vector)
	{
		return false;
	}

	private static bool FloatValidation(float value)
	{
		return false;
	}
}
