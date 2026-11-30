using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;

namespace Models.Physics.PhysicsOverlaps
{
	public interface IPhysicsOverlaps
	{
		void Overlaps(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void Overlaps(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsBakedStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsBakedStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsRuntimeStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsRuntimeStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsRuntimeDynamic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsRuntimeDynamic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsRuntime(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsRuntime(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsStatic(PhysicsData data, [In][IsReadOnly] ref AABB aabb, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);

		void OverlapsStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<int, bool> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result);
	}
}
