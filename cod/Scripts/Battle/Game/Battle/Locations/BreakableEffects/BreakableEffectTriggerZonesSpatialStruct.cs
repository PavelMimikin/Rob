using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utils.TriggerZones;

namespace Game.Battle.Locations.BreakableEffects
{
	public static class BreakableEffectTriggerZonesSpatialStruct
	{
		private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Init()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddBreakableEffect(Collider collider, Action<int, Collider> onTriggerEnter)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveBreakableEffect(int spatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddEntity(Collider collider)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveEntity(int entitySpatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void UpdateEntity(int spatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RaycastBreakableEffects(Ray ray, float rayLength, List<ValueTuple<int, RaycastHit>> results)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void OverlapSphereBreakableEffects(Vector3 origin, float radius, List<ValueTuple<int, Vector3>> results)
		{
		}
	}
}
