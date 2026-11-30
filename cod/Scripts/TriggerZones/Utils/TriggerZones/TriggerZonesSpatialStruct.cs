using System;
using System.Collections.Generic;
using Models.Physics.BVHTree;
using Models.Physics.RegularGrid;
using UnityEngine;

namespace Utils.TriggerZones
{
	public static class TriggerZonesSpatialStruct
	{
		private static readonly IBVHTree _tree;

		private static readonly IPhysicsRegularGrid _regularGrid;

		private const int _nullId = -1;

		public static TriggerZonesSpatialStructData BuildData(float positionChangeTolerance = 0.1f, float orientationChangeTolerance = 0.1f, float zoneCenterX = 0f, float zoneCenterY = 0f, float zoneCenterZ = 0f, float zoneExtensionX = 250f, float zoneExtensionY = 250f, float zoneExtensionZ = 250f, float regularGridCellSize = 5f, int startCapacity = 32)
		{
			return null;
		}

		public static int AddTriggerZone(TriggerZonesSpatialStructData data, Collider collider, bool isDynamic, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		public static void RemoveTriggerZone(TriggerZonesSpatialStructData data, int triggerZoneId)
		{
		}

		public static int AddEntity(TriggerZonesSpatialStructData data, Collider collider, bool isDynamic, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		public static void RemoveEntity(TriggerZonesSpatialStructData data, int entityId)
		{
		}

		public static void UpdateAllTriggerZones(TriggerZonesSpatialStructData data)
		{
		}

		public static void UpdateAllEntities(TriggerZonesSpatialStructData data)
		{
		}

		public static void UpdateTriggerZone(TriggerZonesSpatialStructData data, int triggerZoneId)
		{
		}

		public static void UpdateEntity(TriggerZonesSpatialStructData data, int entityId)
		{
		}

		private static bool IsFinite(Vector3 vector)
		{
			return false;
		}

		private static void LogNonFiniteBoundsOnce(ref TriggerZonesEntityData entity, Vector3 boundsMin, Vector3 boundsMax)
		{
		}

		private static void OnTriggerZoneTransformChanged(TriggerZonesSpatialStructData data, int triggerZoneId)
		{
		}

		private static void OnEntityTransformChanged(TriggerZonesSpatialStructData data, int entityId)
		{
		}

		public static void RaycastTriggerZones(TriggerZonesSpatialStructData data, Ray ray, float rayLength, List<ValueTuple<int, RaycastHit>> results)
		{
		}

		public static void OverlapSphereTriggerZones(TriggerZonesSpatialStructData data, Vector3 origin, float radius, List<ValueTuple<int, Vector3>> results)
		{
		}

		private static void ExitFromAllTriggerZoneContacts(TriggerZonesSpatialStructData data, int triggerZoneId)
		{
		}

		private static void ExitFromAllEntityContacts(TriggerZonesSpatialStructData data, int entityId)
		{
		}

		private static int ReserveDataForTriggerZone(TriggerZonesSpatialStructData data)
		{
			return 0;
		}

		private static void FreeDataForTriggerZone(TriggerZonesSpatialStructData data, int triggerZoneId)
		{
		}

		private static int ReserveDataForTriggerZoneDynamicGroup(TriggerZonesSpatialStructData data)
		{
			return 0;
		}

		private static void FreeDataForTriggerZoneDynamicGroup(TriggerZonesSpatialStructData data, int triggerZoneDynamicGroupId)
		{
		}

		private static int ReserveDataForEntity(TriggerZonesSpatialStructData data)
		{
			return 0;
		}

		private static void FreeDataForEntity(TriggerZonesSpatialStructData data, int entityId)
		{
		}

		private static int ReserveDataForEntityDynamicGroup(TriggerZonesSpatialStructData data)
		{
			return 0;
		}

		private static void FreeDataForEntityDynamicGroup(TriggerZonesSpatialStructData data, int entityDynamicGroupId)
		{
		}

		private static HashSet<int> GetHashSet(TriggerZonesSpatialStructData data)
		{
			return null;
		}

		private static void FreeHashSet(TriggerZonesSpatialStructData data, HashSet<int> hashSet)
		{
		}
	}
}
