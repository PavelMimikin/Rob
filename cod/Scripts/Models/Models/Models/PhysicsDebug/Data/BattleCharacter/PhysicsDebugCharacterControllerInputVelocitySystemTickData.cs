using System.Numerics;
using Models.Models.CharacterController;

namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugCharacterControllerInputVelocitySystemTickData
	{
		public CharacterMovementType CharacterMovementType;

		public Vector3 LastInputVelocityBeforeUpdate;

		public Vector3 LastInputVelocityAfterUpdate;

		public Vector3 VelocityBasisX;

		public Vector3 VelocityBasisY;

		public Vector3 VelocityBasisZ;

		public Vector3 TargetInputVelocityDirection;

		public float TargetInputVelocityMagnitude;

		public Vector3 InputVelocityDirection;

		public float InputVelocityMagnitude;

		public Vector3 LastInputVelocity;

		public void Clear()
		{
		}

		public void CopyFrom(PhysicsDebugCharacterControllerInputVelocitySystemTickData source)
		{
		}
	}
}
