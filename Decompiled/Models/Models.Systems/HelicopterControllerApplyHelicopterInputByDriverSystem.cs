using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterHelicopterInput;
using Models.Models.HelicopterControlOwner;
using Models.Models.HelicopterRotationInput;
using Models.Models.HelicopterThrustInput;
using Models.Models.HelicopterTiltInput;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleEngine;
using Models.Models.VehicleSeats;
using Models.Physics.PhysicsBodies;

namespace Models.Systems;

public abstract class HelicopterControllerApplyHelicopterInputByDriverSystem : System<(PhysicsBodyId bodyId, HelicopterControlOwnerModel controlOwner, HelicopterThrustInputModel thrustInput, VehicleEngineModel engine, HelicopterTiltInputModel tiltInput, HelicopterRotationInputModel rotationInput, VehicleSleepTickDataModel sleepTickData, VehicleSeatsModel vehicleSeatsModel)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

	protected HelicopterControllerApplyHelicopterInputByDriverSystem(PhysicsSceneModel physicsSceneModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	protected abstract void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters);

	private float GetThrustInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling)
	{
		return 0f;
	}

	private (float, float) GetTiltInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling)
	{
		return default;
	}

	private float GetRotationInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling)
	{
		return 0f;
	}
}
