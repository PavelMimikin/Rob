using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.BattleCharacter
{
	[Serializable]
	public struct PhysicsDebugBattleCharacterWaterCheckByCollisionsView
	{
		[Space]
		public string CharacterState;

		public bool IsWaterCheckState;

		[Space]
		public Vector3 BodyPosition;

		public float CapsuleLength;

		public float CapsuleRadius;

		[Space]
		public bool WaterFound;

		public int WaterEntityId;

		public float WaterSurfacePlaneDistance;

		[Space]
		[Header("Debug Draw Settings")]
		public bool ShowPhysicsState;

		[IsReadOnly]
		public void OnDrawGizmos()
		{
		}
	}
}
