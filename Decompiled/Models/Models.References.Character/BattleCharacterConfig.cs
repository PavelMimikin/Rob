using System.Numerics;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class BattleCharacterConfig
{
	public InteractDescription InteractDescription { get; }

	public PhysicsCharacterConfig PhysicsCharacter { get; }

	public BattleCharacterSkeletonDeformationConfig SkeletonDeformation { get; }

	public int MaxHealth { get; }

	public int CriticalHealth { get; }

	public TripodDescription CameraStand { get; }

	public TripodDescription CameraCrouch { get; }

	public float CameraRadius { get; }

	public float CameraRadiusCastAgainstTripodHandModifier { get; }

	public long SprintTransitionTime { get; }

	public long SprintCooldownTime { get; }

	public float MaxSprintAngleDot { get; }

	public long CrouchTransitionTime { get; }

	public int StartInventoryLinesCount { get; }

	public int StartPocketsCount { get; }

	public CharacterSpeed EmptyHandsCharacterSpeed { get; }

	public CharacterSpeed CargoCharacterSpeed { get; }

	public CharacterSpeed KnockoutCharacterSpeed { get; }

	public CharacterSpeed SwimmingCharacterSpeed { get; }

	public float ForwardSpeedMinCos { get; }

	public float SideSpeedMinCos { get; }

	public float JumpStartVelocityY { get; }

	public float AirControlAcceleration { get; }

	public float AirControlMaxVelocity { get; }

	public float WeaponSpreadMovingSqrThreshold { get; }

	public float CheatSprintModifier { get; }

	public float BlockableShotRange { get; }

	public Vector3 GrenadeThrowPositionStandOffset { get; }

	public Vector3 GrenadeThrowPositionCrouchOffset { get; }

	public float DeathFromWaterOffsetY { get; }

	public float SprintRelativeVelocityThreshold { get; }

	public BattleCharacterStaminaConfig Stamina => null;

	public long MaxTimeFallingToRegister { get; }

	public BattleCharacterConfig(InteractDescription interactDescription, int maxHealth, int criticalHealth, long sprintTransitionTime, long sprintCooldownTime, float maxSprintAngleDot, long crouchTransitionTime, int startInventoryLinesCount, int startPocketsCount, float forwardSpeedMinCos, float sideSpeedMinCos, CharacterSpeed emptyHandsCharacterSpeed, CharacterSpeed cargoCharacterSpeed, CharacterSpeed knockoutCharacterSpeed, float airControlAcceleration, float airControlMaxVelocity, float jumpStartVelocityY, float weaponSpreadMovingSqrThreshold, float cheatSprintModifier, TripodDescription cameraStand, TripodDescription cameraCrouch, float blockableShotRange, float cameraRadius, float cameraRadiusCastAgainstTripodHandModifier, Vector3 grenadeThrowPositionStandOffset, Vector3 grenadeThrowPositionCrouchOffset, float deathFromWaterOffsetY, float sprintRelativeVelocityThreshold, CharacterSpeed swimmingCharacterSpeed, PhysicsCharacterConfig physicsCharacter, BattleCharacterSkeletonDeformationConfig skeletonDeformation, long maxTimeFallingToRegister)
	{
	}
}
