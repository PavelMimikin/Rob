using System.Numerics;
using Models.Models.CharacterController;
using Models.References.Character;

namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugBattleCharacterTickData
	{
		public readonly BattleCharacterConfig Config;

		public CharacterMovementType MovementType;

		public Vector2 MoveInput;

		public Vector3 LookInput;

		public CharacterMovementType AirVelocityYMovementType;

		public float AirVelocityY;

		public float AirIntegratedVelocityY;

		public bool AirVelocityYChangeEvent;

		public float AirVelocityYChangeEventOldValue;

		public float AirVelocityYChangeEventNewValue;

		public bool VelocityYWaterSoftCollisionCorrection;

		public bool AirVelocityYChangeByObstacleEvent;

		public float AirVelocityYChangeByObstacleEventOldValue;

		public float AirVelocityYChangeByObstacleEventNewValue;

		public bool FallDamageTrackActive;

		public float FallDamageTrackStartPositionY;

		public float FallDamageTrackStopDistance;

		public readonly PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData GroundAndWaterCheckBySphereCastData;

		public readonly PhysicsDebugBattleCharacterWaterTickData WaterData;

		public readonly PhysicsDebugBattleCharacterHeightAboveWaterTickData HeightAboveWaterData;

		public readonly PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData WaterCheckByCollisionsData;

		public readonly PhysicsDebugCharacterControllerInputVelocitySystemTickData CharacterControllerInputVelocitySystemData;

		public readonly PhysicsDebugBattleCharacterSubTickData[] SubTicks;

		public PhysicsDebugBattleCharacterTickData(BattleCharacterConfig config)
		{
		}

		public void Clear()
		{
		}

		public PhysicsDebugBattleCharacterTickData Copy()
		{
			return null;
		}
	}
}
