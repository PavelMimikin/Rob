using System;
using System.Collections.Generic;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;

namespace Models.Physics.PhysicsOverlaps;

public interface IPhysicsOverlaps
{
	void Overlaps(PhysicsData data, in AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void Overlaps(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsBakedStatic(PhysicsData data, in AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsBakedStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsRuntimeStatic(PhysicsData data, in AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsRuntimeStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsRuntimeDynamic(PhysicsData data, in AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsRuntimeDynamic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsRuntime(PhysicsData data, in AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsRuntime(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsStatic(PhysicsData data, in AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

	void OverlapsStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);
}
