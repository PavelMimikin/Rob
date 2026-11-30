using System;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.BattleCharacter
{
	[Serializable]
	public struct PhysicsDebugBattleCharacterWaterView
	{
		[Space]
		public bool WaterFoundBySphereCast;

		public int WaterZoneEntityIdBySphereCast;

		public float WaterZoneSurfacePlaneDistanceBySphereCast;

		[Space]
		public bool WaterFoundByCollision;

		public int WaterZoneEntityIdByCollision;

		public float WaterZoneSurfacePlaneDistanceByCollision;

		[Space]
		public bool WaterFound;

		public float WaterZoneSurfacePlaneDistance;
	}
}
