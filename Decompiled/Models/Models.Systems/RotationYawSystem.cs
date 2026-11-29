using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.CharacterController;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.CharacterValidation;
using Models.Models.CharacterVelocity;
using Models.Models.DesiredYaw;
using Models.Models.ItemActionProcess;
using Models.Models.Knockdown;
using Models.Models.Knockout;
using Models.Models.LookDirection;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.TransformModel;
using Models.Models.Turning;
using Models.Models.VectorInput;
using Models.Models.WorldEntities;
using Models.Models.YawTowardsWorldObjects;
using Models.References.Character;

namespace Models.Systems;

public class RotationYawSystem : System<(CharacterControllerModel character, CharacterVelocityModel velocityModel, IPrimitiveModel<bool> isSprintingModel, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, LookDirectionModel lookDirectionModel, IBattleCharacterStateModel stateModel, TurningModel turningModel, BattleCharacterConfig characterDescription, BattleStanceModel battleStanceModel, VectorInputModel moveInputModel, DesiredYawModel desiredYawModel, KnockdownModel knockdown, KnockoutModel knockout, CharacterValidationModel characterValidation, YawTowardsWorldObjectsModel yawTowardsWorldObjectsModel, ItemActionProcessModel itemActionProcess)>
{
	private const float _eps = 0.001f;

	private readonly WorldEntitiesModel _worldEntitiesModel;

	private readonly CommonProlongedInteractionHandlersModel _prolongedInteractionHandlers;

	public RotationYawSystem(WorldEntitiesModel worldEntitiesModel, CommonProlongedInteractionHandlersModel prolongedInteractionHandlers)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private float GetDesiredYaw(BattleStanceModel battleStance, CharacterControllerStateDescription characterState, Vector2 characterMoveInput, LookDirectionModel lookDirection, ITransformModel transform, VectorInputModel moveInput, KnockdownModel knockdown, bool isSprinting, DesiredYawModel desiredYaw, KnockoutModel knockout, CharacterValidationModel characterValidation, IBattleCharacterStateModel state, long now, YawTowardsWorldObjectsModel yawTowardsWorldObjectsModel, ItemActionProcessModel itemActionModel, BattleCharacterConfig characterConfig)
	{
		return 0f;
	}

	private bool IsMoveInputBlocked(KnockoutModel knockout, CharacterValidationModel characterValidation, IBattleCharacterStateModel state, KnockdownModel knockdown, long now)
	{
		return false;
	}

	private float GetYaw(ITransformModel transformModel, LookDirectionModel lookDirectionModel, bool isStanding, TurningModel turningModel, long now, BattleCharacterConfig characterConfig, BattleStanceModel battleStance, DesiredYawModel desiredYawModel, float deltaTime, IBattleCharacterStateModel stateModel, ItemActionProcessModel itemActionProcess)
	{
		return 0f;
	}

	private float GetBattleStanceYaw(TurningModel turningModel, ITransformModel transformModel, LookDirectionModel lookDirectionModel, BattleStanceModel battleStance, bool isStanding, long now, BattleCharacterSkeletonDeformationConfig battleCharacterSkeletonDeformationDescription)
	{
		return 0f;
	}

	private float GetKnockedYaw(ITransformModel transformModel, DesiredYawModel desiredYawModel, PhysicsCharacterConfig physicsConfig, float deltaTime)
	{
		return 0f;
	}

	private float GetUnarmedYaw(DesiredYawModel desiredYawModel)
	{
		return 0f;
	}
}
