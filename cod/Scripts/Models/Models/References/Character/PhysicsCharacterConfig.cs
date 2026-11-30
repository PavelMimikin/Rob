using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class PhysicsCharacterConfig
	{
		[CompilerGenerated]
		private readonly float _003CInvMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCharacterVsCharacterRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDefaultRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CStandLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCrouchLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CStepHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundCheckRadiusVsCharacter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundCheckRadiusDefault_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundSurfaceMinCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundSurfaceInWaterMinCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundErrorSoftCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundErrorHardCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWaterErrorCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxDownStepHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLookDirectionPitchThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CForwardMovementConstraintAngle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CIdleBodyYawEasingSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CKnockedBodyYawChangeSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRisingGravityMagnitude_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFallingGravityMagnitude_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CJumpFreeSpaceDistanceAbove_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CJumpDynamicFreeSpaceDistanceAbove_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxFallingSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMinCharacterHeightAboveWaterForCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMinCharacterHeightAboveWaterForKnockout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMinCharacterHeightAboveWaterForArresting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnterSwimmingStateCharacterHeightAboveWater_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLeaveSwimmingStateCharacterHeightAboveWaterHysteresis_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSwimmingStateCharacterHeightAboveWater_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundedVelocityChangeMaxSpeedX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGroundedVelocityChangeMaxSpeedZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSwimmingVelocityChangeMaxSpeedX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSwimmingVelocityChangeMaxSpeedZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVelocityMultiplierOnGrounded_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSprintYawAngularSpeedPerTick_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSprintYawAngularSpeedSin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSprintYawAngularSpeedCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CStuckInFallingStateCounterMaxValue_003Ek__BackingField;

		public float InvMass
		{
			[CompilerGenerated]
			get
			{
				return _003CInvMass_003Ek__BackingField;
			}
		}

		public float CharacterVsCharacterRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterVsCharacterRadius_003Ek__BackingField;
			}
		}

		public float DefaultRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultRadius_003Ek__BackingField;
			}
		}

		public float StandLength
		{
			[CompilerGenerated]
			get
			{
				return _003CStandLength_003Ek__BackingField;
			}
		}

		public float CrouchLength
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchLength_003Ek__BackingField;
			}
		}

		public float StepHeight
		{
			[CompilerGenerated]
			get
			{
				return _003CStepHeight_003Ek__BackingField;
			}
		}

		public float GroundCheckRadiusVsCharacter
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundCheckRadiusVsCharacter_003Ek__BackingField;
			}
		}

		public float GroundCheckRadiusDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundCheckRadiusDefault_003Ek__BackingField;
			}
		}

		public float GroundSurfaceMinCos
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundSurfaceMinCos_003Ek__BackingField;
			}
		}

		public float GroundSurfaceInWaterMinCos
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundSurfaceInWaterMinCos_003Ek__BackingField;
			}
		}

		public float GroundErrorSoftCorrection
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundErrorSoftCorrection_003Ek__BackingField;
			}
		}

		public float GroundErrorHardCorrection
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundErrorHardCorrection_003Ek__BackingField;
			}
		}

		public float WaterErrorCorrection
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterErrorCorrection_003Ek__BackingField;
			}
		}

		public float MaxDownStepHeight
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDownStepHeight_003Ek__BackingField;
			}
		}

		public float LookDirectionPitchThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CLookDirectionPitchThreshold_003Ek__BackingField;
			}
		}

		public float ForwardMovementConstraintAngle
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardMovementConstraintAngle_003Ek__BackingField;
			}
		}

		public float IdleBodyYawEasingSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CIdleBodyYawEasingSpeed_003Ek__BackingField;
			}
		}

		public float KnockedBodyYawChangeSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockedBodyYawChangeSpeed_003Ek__BackingField;
			}
		}

		public float RisingGravityMagnitude
		{
			[CompilerGenerated]
			get
			{
				return _003CRisingGravityMagnitude_003Ek__BackingField;
			}
		}

		public float FallingGravityMagnitude
		{
			[CompilerGenerated]
			get
			{
				return _003CFallingGravityMagnitude_003Ek__BackingField;
			}
		}

		public float JumpFreeSpaceDistanceAbove
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpFreeSpaceDistanceAbove_003Ek__BackingField;
			}
		}

		public float JumpDynamicFreeSpaceDistanceAbove
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpDynamicFreeSpaceDistanceAbove_003Ek__BackingField;
			}
		}

		public float MaxFallingSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxFallingSpeed_003Ek__BackingField;
			}
		}

		public float MinCharacterHeightAboveWaterForCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CMinCharacterHeightAboveWaterForCrouch_003Ek__BackingField;
			}
		}

		public float MinCharacterHeightAboveWaterForKnockout
		{
			[CompilerGenerated]
			get
			{
				return _003CMinCharacterHeightAboveWaterForKnockout_003Ek__BackingField;
			}
		}

		public float MinCharacterHeightAboveWaterForArresting
		{
			[CompilerGenerated]
			get
			{
				return _003CMinCharacterHeightAboveWaterForArresting_003Ek__BackingField;
			}
		}

		public float EnterSwimmingStateCharacterHeightAboveWater
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterSwimmingStateCharacterHeightAboveWater_003Ek__BackingField;
			}
		}

		public float LeaveSwimmingStateCharacterHeightAboveWaterHysteresis
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveSwimmingStateCharacterHeightAboveWaterHysteresis_003Ek__BackingField;
			}
		}

		public float SwimmingStateCharacterHeightAboveWater
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingStateCharacterHeightAboveWater_003Ek__BackingField;
			}
		}

		public float GroundedVelocityChangeMaxSpeedX
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundedVelocityChangeMaxSpeedX_003Ek__BackingField;
			}
		}

		public float GroundedVelocityChangeMaxSpeedZ
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundedVelocityChangeMaxSpeedZ_003Ek__BackingField;
			}
		}

		public float SwimmingVelocityChangeMaxSpeedX
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingVelocityChangeMaxSpeedX_003Ek__BackingField;
			}
		}

		public float SwimmingVelocityChangeMaxSpeedZ
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingVelocityChangeMaxSpeedZ_003Ek__BackingField;
			}
		}

		public float VelocityMultiplierOnGrounded
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocityMultiplierOnGrounded_003Ek__BackingField;
			}
		}

		public float SprintYawAngularSpeedPerTick
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintYawAngularSpeedPerTick_003Ek__BackingField;
			}
		}

		public float SprintYawAngularSpeedSin
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintYawAngularSpeedSin_003Ek__BackingField;
			}
		}

		public float SprintYawAngularSpeedCos
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintYawAngularSpeedCos_003Ek__BackingField;
			}
		}

		public byte StuckInFallingStateCounterMaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CStuckInFallingStateCounterMaxValue_003Ek__BackingField;
			}
		}

		public PhysicsCharacterConfig(float invMass, float characterVsCharacterRadius, float defaultRadius, float standLength, float crouchLength, float stepHeight, float groundCheckRadiusVsCharacter, float groundCheckRadiusDefault, float groundSurfaceMinCos, float maxDownStepHeight, float lookDirectionPitchThreshold, float forwardMovementConstraintAngle, float jumpFreeSpaceDistanceAbove, float risingGravityMagnitude, float fallingGravityMagnitude, float jumpDynamicFreeSpaceDistanceAbove, float idleBodyYawEasingSpeed, float maxFallingSpeed, float knockedBodyYawChangeSpeed, float waterErrorCorrection, float minCharacterHeightAboveWaterForCrouch, float enterSwimmingStateCharacterHeightAboveWater, float leaveSwimmingStateCharacterHeightAboveWaterHysteresis, float swimmingStateCharacterHeightAboveWater, float minCharacterHeightAboveWaterForKnockout, float groundErrorSoftCorrection, float groundErrorHardCorrection, float groundSurfaceInWaterMinCos, float minCharacterHeightAboveWaterForArresting, float velocityMultiplierOnGrounded, float groundedVelocityChangeMaxSpeedX, float groundedVelocityChangeMaxSpeedZ, float swimmingVelocityChangeMaxSpeedX, float swimmingVelocityChangeMaxSpeedZ, float sprintYawAngularSpeedPerTick, byte stuckInFallingStateCounterMaxValue)
		{
		}
	}
}
