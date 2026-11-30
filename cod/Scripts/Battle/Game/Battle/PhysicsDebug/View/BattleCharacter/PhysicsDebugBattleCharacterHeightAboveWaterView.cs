using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.BattleCharacter
{
	[Serializable]
	public struct PhysicsDebugBattleCharacterHeightAboveWaterView
	{
		[Space]
		public bool WaterFound;

		[Space]
		public Vector3 BodyPosition;

		public float CapsuleLength;

		public float CapsuleRadius;

		[Space]
		public float CharacterCapsuleLength;

		public float CharacterCapsuleRadius;

		[Space]
		public float WaterZoneSurfacePlaneDistance;

		public float CharacterTopPointY;

		public float CharacterHeightAboveWater;

		[Space]
		public bool EnteredDeepWaterByCrouch;

		public bool CharacterHeightAboveWaterChangedByCrouch;

		public float CharacterHeightAboveWaterByCrouch;

		[Space]
		public bool EnteredDeepWaterByKnockout;

		[Space]
		public float CharacterHeightAboveWaterResult;

		[Space]
		[Header("Debug Draw Settings")]
		public bool ShowPhysicsState;

		public bool ShowCharacterCapsuleState;

		[Space]
		public bool ShowBaseCharacterHeightAboveWater;

		public bool ShowResultCharacterHeightAboveWater;

		[IsReadOnly]
		public void OnDrawGizmos()
		{
		}
	}
}
