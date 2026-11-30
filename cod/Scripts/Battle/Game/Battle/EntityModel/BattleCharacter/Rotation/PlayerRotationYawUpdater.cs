using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BreakableColliderSet;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Rotation;
using Game.Global.Character;
using Models.Models.Armed;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.CharacterValidation;
using Models.Models.CharacterVelocity;
using Models.Models.DesiredYaw;
using Models.Models.ItemActionProcess;
using Models.Models.Knockdown;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.TransformModel;
using Models.Models.YawTowardsWorldObjects;
using Models.References.Character;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class PlayerRotationYawUpdater : IUpdater
	{
		private const float _eps = 0.001f;

		private const float _affixTotalDuration = 0.2f;

		private const float _sprintRotationSpeed = 8f;

		private const float _easingSpeed = 13f;

		private readonly BattleStanceModel _battleStanceModel;

		private readonly CharacterRotationModel _rotation;

		private readonly PlayerTurningModel _turning;

		private readonly INow _now;

		private readonly BattleCharacterConfig _characterConfig;

		private readonly PlayerMovementInputModel _movementInputModel;

		private readonly CharacterVelocityModel _characterVelocityModel;

		private readonly ArmedModel _armedModel;

		private readonly DesiredYawModel _desiredYawModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly KnockdownModel _knockdownModel;

		private readonly KnockoutModel _knockoutModel;

		private readonly CharacterValidationModel _characterValidationModel;

		private readonly IBattleCharacterStateModel _state;

		private readonly ITransformModel _transformModel;

		private readonly YawTowardsWorldObjectsModel _yawTowardsWorldObjects;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private readonly IPrimitiveModel<bool> _isSprinting;

		private readonly AutoLootAfterBreakColliderModel _autoLootAfterBreak;

		private readonly CommonProlongedInteractionHandlersModel _prolongedInteractionHandlers;

		private bool _wasStanding;

		private float _affixTimeLeft;

		private float _affixAngle;

		private bool _threwWhileAirborne;

		public PlayerRotationYawUpdater(BattleCharacterModel battleCharacterModel, CharacterRotationModel rotation, PlayerTurningModel turning, AutoLootAfterBreakColliderModel autoLootAfterBreak, INow now, DesiredYawModel desiredYawModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateDesiredYaw()
		{
		}

		private float GetYaw(bool isStanding, bool isInputZero)
		{
			return 0f;
		}

		private float GetBattleStanceYaw(bool isStanding, bool isInputZero)
		{
			return 0f;
		}

		private void BeginTransitionToMovement()
		{
		}

		private float EvaluateIntermediateRotationAffix()
		{
			return 0f;
		}

		private float GetUnarmedYaw()
		{
			return 0f;
		}

		private bool IsMoveInputBlocked()
		{
			return false;
		}

		private bool TryGetYawTowardsBreakObjectChainedWithLoot(out float yaw)
		{
			yaw = default(float);
			return false;
		}

		private float GetCharactersYawTowardsObject(float objectX, float objectZ)
		{
			return 0f;
		}
	}
}
