using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsBodies;
using Models.Models.Vehicle;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.Manifolds.Data.Input;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticBodies.Data;
using Models.Physics.Utils;

namespace Models.Physics.NarrowPhase.NarrowPhaseCallbacks
{
	public class ShooterNarrowPhaseCallback : INarrowPhaseCallback
	{
		private readonly PhysicsBodiesModel _physicsBodiesModel;

		public ShooterNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void PrepareRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private void PrepareVehicleVsVehicleContactCalculations(VehicleModel vehicle1, VehicleModel vehicle2, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		private void PreparePlayerVsPlayerContactCalculations(BattleCharacterModel player1, BattleCharacterModel player2, ref RigidBodyData body1, ref RigidBodyData body2, ref PlayerShapeData playerShape1, ref PlayerShapeData playerShape2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput)
		{
		}

		public void UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos)
		{
		}

		public void UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos)
		{
		}

		private void HandleFrictionCarVsEnvironment([In][IsReadOnly] ref Span<float> vehicleTransformMatrix, bool reversed, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos)
		{
		}

		private bool IsSet(int userType, int flag)
		{
			return false;
		}

		void INarrowPhaseCallback.UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos)
		{
		}

		void INarrowPhaseCallback.UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos)
		{
		}
	}
}
