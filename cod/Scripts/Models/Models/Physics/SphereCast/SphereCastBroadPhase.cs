using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Physics.BVHTree;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid;
using Models.Physics.Scene;
using Models.Physics.SphereCast.Data;

namespace Models.Physics.SphereCast
{
	public static class SphereCastBroadPhase
	{
		private static readonly IBVHTree _bvhTree;

		private static readonly IPhysicsRegularGrid _regularGrid;

		private static readonly List<int> _overlapsQueryResult;

		public static void ClearResult(SphereCastBroadPhaseResult result)
		{
		}

		public static void RuntimeStaticTreeQuery(PhysicsData data, [In][IsReadOnly] ref AABB bounds, Func<int, bool> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, SphereCastBroadPhaseResult result)
		{
		}

		public static void BakedStaticTreeQuery(PhysicsData data, [In][IsReadOnly] ref AABB bounds, Func<int, bool> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, SphereCastBroadPhaseResult result)
		{
		}

		public static void RuntimeDynamicRegularGridQuery(PhysicsData data, [In][IsReadOnly] ref AABB bounds, Func<int, bool> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, SphereCastBroadPhaseResult result)
		{
		}

		private static void AddBodyToResult(SphereCastBroadPhaseResult result, PhysicsBodyId bodyId)
		{
		}
	}
}
