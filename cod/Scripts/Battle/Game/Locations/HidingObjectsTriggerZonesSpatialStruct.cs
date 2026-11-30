using System;
using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Location;
using UnityEngine;
using Utils.TriggerZones;

namespace Game.Locations
{
	public static class HidingObjectsTriggerZonesSpatialStruct
	{
		private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Init()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddHidingObjectView(HidingObjectView hidingObjectView)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveHidingObjectView(int hidingObjectSpatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddHidingInteractionView(HidingInteractionView hidingInteractionView, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveHidingInteractionView(int hidingInteractionSpatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void UpdateHidingObjectView(int spatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void UpdateHidingInteractionView(int spatialStructId)
		{
		}
	}
}
