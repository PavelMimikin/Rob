using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Models.PhysicsScene;
using Models.Models.WaterZone;
using Models.Models.WorldWaterZonesModel;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using UnityEngine;
using Utils.Geometry;

namespace Game.Battle.EntityModel.Water
{
	public class WorldWaterZonesClientModel : IWorldWaterZonesModel
	{
		private struct WaterZoneLocalData
		{
			public OrientedBoundingBox OrientedBoundingBox;

			public Matrix4x4 TransformMatrix;

			public WaterZoneModel WaterZone;
		}

		private readonly IWorldWaterZonesModel _worldWaterZones;

		private readonly PhysicsLinkedListData<WaterZoneLocalData> _waterZones;

		private readonly Dictionary<PhysicsBodyId, int> _bodyIdToLocalId;

		private readonly List<PhysicsBodyId> _queryBodyIdResult;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public WorldWaterZonesClientModel(PhysicsSceneModel physicsSceneModel, int capacity = 32)
		{
		}

		public void Add(WaterZoneModel waterZone)
		{
		}

		public void Remove(WaterZoneModel waterZone)
		{
		}

		public void Clear()
		{
		}

		public bool TryGetOBB(PhysicsBodyId bodyId, out OBB obb)
		{
			obb = default(OBB);
			return false;
		}

		public void OverlapsQuery([In][IsReadOnly] ref Vector3 min, [In][IsReadOnly] ref Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result)
		{
		}

		public bool IntersectionTest(PhysicsBodyId bodyId, bool useCachedContactsFromPhysics, bool excludeDecorative, out WaterZoneModel result)
		{
			result = null;
			return false;
		}

		public int GetOrientedBoundingBoxes(bool excludeDecorative, Span<OrientedBoundingBox> result)
		{
			return 0;
		}

		public bool IntersectsWithWaterRoughly([In][IsReadOnly] ref Bounds bounds, bool excludeDecorative, out float normalizedOverlapPositionY)
		{
			normalizedOverlapPositionY = default(float);
			return false;
		}

		private bool Intersects([In][IsReadOnly] ref Bounds bounds, ref WaterZoneLocalData waterZoneLocalData, out float normalizedOverlapPositionY)
		{
			normalizedOverlapPositionY = default(float);
			return false;
		}

		private void GetBoundariesWithinWaterZoneSpace(Bounds bounds, ref WaterZoneLocalData waterZoneLocalData, out Vector3 minA, out Vector3 maxA, out Vector3 minB, out Vector3 maxB)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			minA = default(Vector3);
			maxA = default(Vector3);
			minB = default(Vector3);
			maxB = default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool Intersects([In][IsReadOnly] ref Vector3 minA, [In][IsReadOnly] ref Vector3 maxA, [In][IsReadOnly] ref Vector3 minB, [In][IsReadOnly] ref Vector3 maxB)
		{
			return false;
		}

		void IWorldWaterZonesModel.OverlapsQuery([In][IsReadOnly] ref Vector3 min, [In][IsReadOnly] ref Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result)
		{
		}
	}
}
