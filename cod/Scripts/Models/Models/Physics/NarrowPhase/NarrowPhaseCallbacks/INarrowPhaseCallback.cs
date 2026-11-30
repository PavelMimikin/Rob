using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.Manifolds.Data.Input;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.StaticBodies.Data;
using Models.Physics.Utils;

namespace Models.Physics.NarrowPhase.NarrowPhaseCallbacks
{
	public interface INarrowPhaseCallback
	{
		void PrepareRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput);

		void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput);

		void UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos);

		void UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, [In][IsReadOnly] ref Span<ManifoldPoint> manifoldPoints, [In][IsReadOnly] ref Span<NarrowPhaseContactPointInfo> manifoldInfos);
	}
}
