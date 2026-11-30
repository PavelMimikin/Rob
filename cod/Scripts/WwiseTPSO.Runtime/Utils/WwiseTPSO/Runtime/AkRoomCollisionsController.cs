using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utils.TriggerZones;

namespace Utils.WwiseTPSO.Runtime
{
	public static class AkRoomCollisionsController
	{
		private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData;

		public static void Init()
		{
		}

		public static void Destroy()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddRoom(Collider collider, Action<int, Collider> onTriggerEnterCallback, Action<int, Collider> onTriggerExitCallback)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveRoom(int id)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddRoomAwareObject(Collider collider)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void RemoveRoomAwareObject(int id)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Update()
		{
		}
	}
}
