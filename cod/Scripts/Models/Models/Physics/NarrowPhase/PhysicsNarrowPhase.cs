using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Input;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.NarrowPhase.Data;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.StaticBodies.Data;
using Models.Physics.Utils;

namespace Models.Physics.NarrowPhase
{
	public static class PhysicsNarrowPhase
	{
		private const int _pcmMaxPointsCount = 4;

		private const float _pcmLoseContactSqrDistance = 0.0025000002f;

		private const float _pcmLoseContactNormalDot = 0.98f;

		private const float _pcmSamePointSqrDistance = 0.01f;

		private const float _pcmDepthAlignDistance = 0.001f;

		private const float _pcmDepthAlignNormalDot = 0.98f;

		public static PhysicsNarrowPhaseData BuildData()
		{
			return null;
		}

		public static void PrepareSphereVsSphereContactCalculations([In][IsReadOnly] ref Vector3 position1, float radius1, byte surfaceType1, [In][IsReadOnly] ref Vector3 position2, float radius2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PreparePlayerVsPlayerContactCalculations([In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float restitution1, float friction1, [In][IsReadOnly] ref Vector3 position2, float length2, float radius2, byte surfaceType2, float restitution2, float friction2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PrepareBoxVsBoxContactCalculations([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, [In][IsReadOnly] ref Vector3 size1, byte surfaceType1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, [In][IsReadOnly] ref Vector3 size2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PrepareDefaultRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void PrepareDefaultRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private static void PrepareDefaultSingleShapeRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private static void PrepareDefaultMultiShapeRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private static void PrepareDefaultSingleShapeRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private static void PrepareDefaultMultiShapeRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void MakeContactCalculations([In][IsReadOnly] ref ManifoldSettings manifoldSettings, PhysicsListData<NarrowPhaseContactCache> contactCachesPrev, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public static void CollectContactCalculationsResult(PhysicsData data, PhysicsManifoldOutputData manifoldOutput, BroadPhaseContactData[] broadPhaseContacts, PhysicsListData<ManifoldPoint> contactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> contactPointsInfo, PhysicsListData<ManifoldPoint> contactPointsManifoldsPrev, PhysicsListData<NarrowPhaseContactPointInfo> contactPointsInfoPrev)
		{
		}

		private static void HandlePCM(PhysicsNarrowPhaseData narrowPhaseData, int oldContactPointsStartPointer, int oldContactPointsCount, PhysicsListData<ManifoldPoint> oldContactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> oldContactPointsInfo, int newContactPointsCount, PhysicsListData<ManifoldPoint> newContactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> newContactPointsInfo, [In][IsReadOnly] ref Span<float> transformMatrix1, [In][IsReadOnly] ref Span<float> transformMatrix2)
		{
		}
	}
}
