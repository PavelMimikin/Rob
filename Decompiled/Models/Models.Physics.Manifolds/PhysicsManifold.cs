using System;
using System.Numerics;
using Models.Physics.Collections.Data;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Input;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Types;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds;

public static class PhysicsManifold
{
	public static void PrepareSphereVsSphereContactCalculations(in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, float radius1, byte surfaceType1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, float radius2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
	{
	}

	public static void PreparePlayerVsPlayerContactCalculations(in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, float length1, float radius1, byte surfaceType1, float restitution1, float friction1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, float length2, float radius2, byte surfaceType2, float restitution2, float friction2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
	{
	}

	public static void PrepareBoxVsBoxContactCalculations(in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, in Quaternion orientation1, in Vector3 size1, byte surfaceType1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, in Quaternion orientation2, in Vector3 size2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
	{
	}

	public static void PrepareRuntimeBodiesContactCalculations(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, in Quaternion orientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, in Quaternion orientation2, ShapeType shapeType2, int shapeId2, int contactCachePrevIndex, int contactCacheIndex, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
	{
	}

	public static void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, in Quaternion orientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, int contactCachePrevIndex, int contactCacheIndex, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
	{
	}

	private static ref T PrepareManifoldTest<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, in Vector3 bodyPosition1, in Quaternion bodyOrientation1, float restitution1, float friction1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, float restitution2, float friction2, bool inverseResult, int maxContactsCount) where T : struct
	{
		throw null;
	}

	public static void MakeContactCalculations(PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput, in ManifoldSettings manifoldSettings, PhysicsListData<NarrowPhaseContactCache> contactCachesPrev, PhysicsListData<NarrowPhaseContactCache> contactCaches)
	{
	}

	private static void MakeBatchContactCalculationsForManifoldTestsInput<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, in ManifoldSettings manifoldSettings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in PhysicsManifoldDelegates.ManifoldBatchTestDelegate<T> manifoldBatchTest) where T : struct
	{
	}

	private static void MakeContactCalculationsForManifoldTestsInput<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, in ManifoldSettings manifoldSettings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in PhysicsManifoldDelegates.ManifoldTestDelegate<T> manifoldTest) where T : struct
	{
	}

	private static void InverseManifoldPoints(in Span<ManifoldPoint> manifoldPoints)
	{
	}

	private static void RecalculateLocalsRelativeToBodyTransform(in PhysicsManifoldTestsInputBodiesData bodies, in Span<ManifoldPoint> manifoldPoints)
	{
	}

	private static void StoreManifoldInfoForManifoldPoints(in Span<NarrowPhaseContactPointInfo> manifoldInfos, in NarrowPhaseContactPointInfo manifoldInfo)
	{
	}
}
