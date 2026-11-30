using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.CharacterSpeed;
using Models.Models.CharacterVelocity;
using Models.Models.Crouch;
using Models.Models.Helicopter;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using Models.Models.TransformModel;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Character;

namespace Models.HitBox.Arg
{
	public static class BlendTreeArgExtensions
	{
		public static void CalculateArgs(ReadOnlySpan<BlendTreeArg> args, long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel, Span<float> argsCalculated)
		{
		}

		public static float CalculateCrouchArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateCrouch(long now, BattleCharacterConfig battleCharacterConfig, CrouchModel crouchModel)
		{
			return 0f;
		}

		public static float CalculateCrouch(long now, BattleCharacterConfig battleCharacterConfig, bool isInTransition, bool isCrouching, long transitionEndTs)
		{
			return 0f;
		}

		public static float CalculateMoveModeXArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateMoveModeYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static Vector2 CalculateMoveModePrev(float velocity, [In][IsReadOnly] ref Vector2 currentMode, float dt)
		{
			return default(Vector2);
		}

		public static Vector2 CalculateMoveMode(Vector2 moveModePrev, float crouch)
		{
			return default(Vector2);
		}

		private static Vector2 CalculateTargetMoveMode(float velocity, [In][IsReadOnly] ref Vector2 currentMode)
		{
			return default(Vector2);
		}

		public static float CalculateRelativeVelocityDirectionXArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateRelativeVelocityDirectionYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateBoxingArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static void CalculateRelativeVelocity(ITransformModel transformModel, CharacterVelocityModel velocityModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, CharacterSpeedModel characterSpeedModel, float dt, out float relativeVelocity, out float relativeVelocityDirectionX, out float relativeVelocityDirectionY)
		{
			relativeVelocity = default(float);
			relativeVelocityDirectionX = default(float);
			relativeVelocityDirectionY = default(float);
		}

		public static float CalculateBaseSpeedForRelativeVelocity(CharacterControllerStateDescription characterControllerState, CharacterSpeedModel speed)
		{
			return 0f;
		}

		public static void CalculateRelativeVelocity([In][IsReadOnly] ref Vector3 tickPositionDiff, [In][IsReadOnly] ref Quaternion lookRotation, float baseSpeed, float dt, out float relativeVelocity, out float relativeVelocityDirectionX, out float relativeVelocityDirectionY)
		{
			relativeVelocity = default(float);
			relativeVelocityDirectionX = default(float);
			relativeVelocityDirectionY = default(float);
		}

		public static float CalculateArmedArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateArmed(BattleCharacterModel character, float armedPrev, float changeSpeed)
		{
			return 0f;
		}

		public static float CalculateVehicleInputXForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateVehicleInputYForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateVehicleInputZForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateCarInputX(CarModel car)
		{
			return 0f;
		}

		public static float CalculateCarInputZ(CarModel car)
		{
			return 0f;
		}

		public static float CalculateHelicopterInputX(HelicopterModel helicopter)
		{
			return 0f;
		}

		public static float CalculateHelicopterInputY(HelicopterModel helicopter)
		{
			return 0f;
		}

		public static float CalculateHelicopterInputZ(HelicopterModel helicopter)
		{
			return 0f;
		}

		public static float CalculateKnockoutDirectionXArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateKnockoutDirectionYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static ValueTuple<float, float> CalculateKnockoutDirection(KnockoutModel knockout, ITransformModel transform)
		{
			return default(ValueTuple<float, float>);
		}

		public static float CalculateSprintArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateSprint(BattleCharacterConfig battleCharacterConfig, float velocity, float currentSprint, float dt)
		{
			return 0f;
		}

		public static float CalculateAimYArgForBlendTree(long now, BattleCharacterModel character, WorldEntitiesModel worldEntitiesModel)
		{
			return 0f;
		}

		public static float CalculateAimY(float pitchAbsThreshold, bool isArmed, BattleStanceDescription battleStance, bool isBreakColliderActive, float pitch, float prevAimY, float lerpSpeed)
		{
			return 0f;
		}

		public static float CalculatePitchThresholdAbsForAimY(BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription)
		{
			return 0f;
		}
	}
}
