using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Character;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.Character
{
	public static class BattleCharacterConfigs
	{
		[CompilerGenerated]
		private static readonly BattleCharacterConfig _003CDefault_003Ek__BackingField;

		public static BattleCharacterConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static BattleCharacterConfig New(InteractDescription interactDescription, int maxHealth, int criticalHealth, long sprintTransitionTime, long sprintCooldownTime, float maxSprintAngleDot, long crouchTransitionTime, int startInventoryLinesCount, int startPocketsCount, float forwardSpeedAngle, float sideSpeedAngle, CharacterSpeed emptyHandsCharacterSpeed, CharacterSpeed cargoCharacterSpeed, CharacterSpeed knockoutCharacterSpeed, float airControlAcceleration, float airControlMaxVelocity, float jumpStartVelocityY, float weaponSpreadMovingThreshold, float cheatSprintModifier, TripodDescription cameraStand, TripodDescription cameraCrouch, float blockableShotRange, float cameraRadius, float cameraRadiusCastAgainstTripodHandModifier, Vector3 grenadeThrowPositionStandOffset, Vector3 grenadeThrowPositionCrouchOffset, float deathFromWaterOffsetY, float sprintRelativeVelocityThreshold, CharacterSpeed swimmingCharacterSpeed, PhysicsCharacterConfig physicsCharacterConfig, BattleCharacterSkeletonDeformationConfig characterSkeletonDeformationConfig, long maxTimeFallingToRegister)
		{
			return null;
		}
	}
}
