using System;
using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Location.Rustling;
using UnityEngine;
using Utils.TriggerZones;

namespace Game.Locations.RustlingBushes
{
	public static class RustlingBushesTriggerZonesSpatialStruct
	{
		private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Init()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddRustlingBush(RustlingBush rustlingBush)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveRustlingBush(int rustlingBushSpatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddRustlingSoundEntity(RustlingSoundView rustlingSoundView, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveRustlingSoundEntity(int rustlingSoundEntitySpatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddBushesSoundEntity(BushesSoundView bushesSoundView, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveBushesSoundEntity(int bushesSoundEntitySpatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void UpdateEntity(int spatialStructId)
		{
		}
	}
}
