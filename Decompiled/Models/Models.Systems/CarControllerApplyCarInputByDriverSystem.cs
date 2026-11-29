using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.CarBurnoutInput;
using Models.Models.CarControlOwner;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarSteering;
using Models.Models.CarSteeringInput;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleEngine;
using Models.Models.VehicleSeats;
using Models.Models.VehicleTransform;
using Models.Models.Velocity;
using Models.Physics.PhysicsBodies;
using Models.References.Car;

namespace Models.Systems;

public abstract class CarControllerApplyCarInputByDriverSystem : System<(PhysicsBodyId bodyId, CarDriveInputModel driveInput, CarSteeringInputModel steeringInput, CarHandBrakeInputModel handBrakeInput, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarControlOwnerModel controlOwner, IPrimitiveModel<bool> handBrake, CarDescription carDescription, VelocityModel linearVelocity, VehicleTransformModel transform, CarSteeringModel steering, VehicleSleepTickDataModel sleepTickData, CarStateTickDataModel stateTickData, IPrimitiveModel<bool> horn, CarBurnoutInputModel burnoutInput, VehicleTransformTickDataModel transformTickData, CarBurnoutTickDataModel burnoutTickData, VehicleSeatsModel vehicleSeatsModel, VehicleEngineModel engine)>
{
	private readonly PhysicsSceneModel _physicsSceneModel;

	private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

	protected CarControllerApplyCarInputByDriverSystem(PhysicsSceneModel physicsSceneModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	protected abstract void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters);

	private static void ResolveDriverAtLookRearviewMirror(VelocityModel linearVelocity, VehicleTransformModel transform, CarMoveInputDescription moveInput, CarDriveInputModel driveInput, long now)
	{
	}
}
