using System;
using System.Runtime.CompilerServices;
using Models.Models.CharacterController;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.BattleCharacter
{
	[Serializable]
	public struct PhysicsDebugCharacterControllerInputVelocitySystemView
	{
		[Space]
		public CharacterMovementType CharacterMovementType;

		[Space]
		public Vector3 LastInputVelocityBeforeUpdate;

		public Vector3 LastInputVelocityAfterUpdate;

		[Space]
		public float LastInputVelocityMagnitudeBeforeUpdate;

		public float LastInputVelocityMagnitudeAfterUpdate;

		[Space]
		public Vector3 VelocityBasisX;

		public Vector3 VelocityBasisY;

		public Vector3 VelocityBasisZ;

		[Space]
		public Vector3 TargetInputVelocityDirection;

		public float TargetInputVelocityMagnitude;

		[Space]
		public Vector3 InputVelocityDirection;

		public float InputVelocityMagnitude;

		public Vector3 LastInputVelocity;

		[Space]
		public float LastInputVelocityMagnitude;

		[Space]
		[Header("Debug Draw Settings")]
		public bool ShowVelocityBasis;

		public bool ShowInputVelocity;

		public bool ShowTargetVelocity;

		[IsReadOnly]
		public void OnDrawGizmos(Transform parent)
		{
		}
	}
}
