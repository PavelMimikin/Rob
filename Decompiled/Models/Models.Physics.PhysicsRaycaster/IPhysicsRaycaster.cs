using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;

namespace Models.Physics.PhysicsRaycaster;

public interface IPhysicsRaycaster
{
	void Raycast(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

	void RaycastBakedStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

	void RaycastRuntimeStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

	void RaycastRuntimeDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

	void RaycastStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

	void RaycastDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

	void RaycastBody(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result);
}
