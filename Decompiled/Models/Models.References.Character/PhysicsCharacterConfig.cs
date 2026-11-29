using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class PhysicsCharacterConfig
{
	public float InvMass { get; }

	public float CharacterVsCharacterRadius { get; }

	public float DefaultRadius { get; }

	public float StandLength { get; }

	public float CrouchLength { get; }

	public float StepHeight { get; }

	public float GroundCheckRadiusVsCharacter { get; }

	public float GroundCheckRadiusDefault { get; }

	public float GroundSurfaceMinCos { get; }

	public float GroundSurfaceInWaterMinCos { get; }

	public float GroundErrorSoftCorrection { get; }

	public float GroundErrorHardCorrection { get; }

	public float WaterErrorCorrection { get; }

	public float MaxDownStepHeight { get; }

	public float LookDirectionPitchThreshold { get; }

	public float ForwardMovementConstraintAngle { get; }

	public float IdleBodyYawEasingSpeed { get; }

	public float KnockedBodyYawChangeSpeed { get; }

	public float RisingGravityMagnitude { get; }

	public float FallingGravityMagnitude { get; }

	public float JumpFreeSpaceDistanceAbove { get; }

	public float JumpDynamicFreeSpaceDistanceAbove { get; }

	public float MaxFallingSpeed { get; }

	public float MinCharacterHeightAboveWaterForCrouch { get; }

	public float MinCharacterHeightAboveWaterForKnockout { get; }

	public float MinCharacterHeightAboveWaterForArresting { get; }

	public float EnterSwimmingStateCharacterHeightAboveWater { get; }

	public float LeaveSwimmingStateCharacterHeightAboveWaterHysteresis { get; }

	public float SwimmingStateCharacterHeightAboveWater { get; }

	public float GroundedVelocityChangeMaxSpeedX { get; }

	public float GroundedVelocityChangeMaxSpeedZ { get; }

	public float SwimmingVelocityChangeMaxSpeedX { get; }

	public float SwimmingVelocityChangeMaxSpeedZ { get; }

	public float VelocityMultiplierOnGrounded { get; }

	public float SprintYawAngularSpeedPerTick { get; }

	public float SprintYawAngularSpeedSin { get; }

	public float SprintYawAngularSpeedCos { get; }

	public byte StuckInFallingStateCounterMaxValue { get; }

	public PhysicsCharacterConfig(float invMass, float characterVsCharacterRadius, float defaultRadius, float standLength, float crouchLength, float stepHeight, float groundCheckRadiusVsCharacter, float groundCheckRadiusDefault, float groundSurfaceMinCos, float maxDownStepHeight, float lookDirectionPitchThreshold, float forwardMovementConstraintAngle, float jumpFreeSpaceDistanceAbove, float risingGravityMagnitude, float fallingGravityMagnitude, float jumpDynamicFreeSpaceDistanceAbove, float idleBodyYawEasingSpeed, float maxFallingSpeed, float knockedBodyYawChangeSpeed, float waterErrorCorrection, float minCharacterHeightAboveWaterForCrouch, float enterSwimmingStateCharacterHeightAboveWater, float leaveSwimmingStateCharacterHeightAboveWaterHysteresis, float swimmingStateCharacterHeightAboveWater, float minCharacterHeightAboveWaterForKnockout, float groundErrorSoftCorrection, float groundErrorHardCorrection, float groundSurfaceInWaterMinCos, float minCharacterHeightAboveWaterForArresting, float velocityMultiplierOnGrounded, float groundedVelocityChangeMaxSpeedX, float groundedVelocityChangeMaxSpeedZ, float swimmingVelocityChangeMaxSpeedX, float swimmingVelocityChangeMaxSpeedZ, float sprintYawAngularSpeedPerTick, byte stuckInFallingStateCounterMaxValue)
	{
	}
}
