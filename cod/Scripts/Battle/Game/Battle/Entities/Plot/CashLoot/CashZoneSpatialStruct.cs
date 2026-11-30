using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utils.TriggerZones;

namespace Game.Battle.Entities.Plot.CashLoot
{
	public static class CashZoneSpatialStruct
	{
		private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Init()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddCashZone(CashZone cashZone)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveCashZone(int spatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddPlayer(Collider collider, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemovePlayer(int spatialStructId)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void UpdatePlayer(int spatialStructId)
		{
		}
	}
}
