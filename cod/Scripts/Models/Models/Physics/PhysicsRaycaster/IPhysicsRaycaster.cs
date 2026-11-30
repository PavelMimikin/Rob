using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;

namespace Models.Physics.PhysicsRaycaster
{
	public interface IPhysicsRaycaster
	{
		void Raycast(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

		void RaycastBakedStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

		void RaycastRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

		void RaycastRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

		void RaycastStatic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

		void RaycastDynamic(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, Func<int, bool> bodyTypeFilter, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result);

		void RaycastBody(PhysicsData data, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result);
	}
}
