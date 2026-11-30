using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

namespace Models.Physics.Manifolds
{
	public static class PhysicsManifold
	{
		public static void PrepareSphereVsSphereContactCalculations([In][IsReadOnly] ref Vector3 bodyPosition1, [In][IsReadOnly] ref Quaternion bodyOrientation1, [In][IsReadOnly] ref Vector3 position1, float radius1, byte surfaceType1, [In][IsReadOnly] ref Vector3 bodyPosition2, [In][IsReadOnly] ref Quaternion bodyOrientation2, [In][IsReadOnly] ref Vector3 position2, float radius2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PreparePlayerVsPlayerContactCalculations([In][IsReadOnly] ref Vector3 bodyPosition1, [In][IsReadOnly] ref Quaternion bodyOrientation1, [In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float restitution1, float friction1, [In][IsReadOnly] ref Vector3 bodyPosition2, [In][IsReadOnly] ref Quaternion bodyOrientation2, [In][IsReadOnly] ref Vector3 position2, float length2, float radius2, byte surfaceType2, float restitution2, float friction2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PrepareBoxVsBoxContactCalculations([In][IsReadOnly] ref Vector3 bodyPosition1, [In][IsReadOnly] ref Quaternion bodyOrientation1, [In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, [In][IsReadOnly] ref Vector3 size1, byte surfaceType1, [In][IsReadOnly] ref Vector3 bodyPosition2, [In][IsReadOnly] ref Quaternion bodyOrientation2, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, [In][IsReadOnly] ref Vector3 size2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PrepareRuntimeBodiesContactCalculations(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 bodyPosition1, [In][IsReadOnly] ref Quaternion bodyOrientation1, [In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, [In][IsReadOnly] ref Vector3 bodyPosition2, [In][IsReadOnly] ref Quaternion bodyOrientation2, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, ShapeType shapeType2, int shapeId2, int contactCachePrevIndex, int contactCacheIndex, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, PhysicsBodyId bodyId1, [In][IsReadOnly] ref Vector3 bodyPosition1, [In][IsReadOnly] ref Quaternion bodyOrientation1, [In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, int contactCachePrevIndex, int contactCacheIndex, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private static ref T PrepareManifoldTest<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, [In][IsReadOnly] ref Vector3 bodyPosition1, [In][IsReadOnly] ref Quaternion bodyOrientation1, float restitution1, float friction1, [In][IsReadOnly] ref Vector3 bodyPosition2, [In][IsReadOnly] ref Quaternion bodyOrientation2, float restitution2, float friction2, bool inverseResult, int maxContactsCount) where T : struct
		{
			throw null;
		}

		public static void MakeContactCalculations(PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, PhysicsListData<NarrowPhaseContactCache> contactCachesPrev, PhysicsListData<NarrowPhaseContactCache> contactCaches)
		{
		}

		private static void MakeBatchContactCalculationsForManifoldTestsInput<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref PhysicsManifoldDelegates.ManifoldBatchTestDelegate<T> manifoldBatchTest) where T : struct
		{
		}

		private static void MakeContactCalculationsForManifoldTestsInput<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, [In][IsReadOnly] ref ManifoldSettings manifoldSettings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref PhysicsManifoldDelegates.ManifoldTestDelegate<T> manifoldTest) where T : struct
		{
		}

		private static void InverseManifoldPoints([In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints)
		{
		}

		private static void RecalculateLocalsRelativeToBodyTransform([In][IsReadOnly] ref PhysicsManifoldTestsInputBodiesData bodies, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints)
		{
		}

		private static void StoreManifoldInfoForManifoldPoints([In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos, [In][IsReadOnly] ref NarrowPhaseContactPointInfo manifoldInfo)
		{
		}
	}
}
