using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"bodyId", "driveInput", "steeringInput", "handBrakeInput", "carMoveInput", "controlOwner", "handBrake", "carDescription", "linearVelocity", "transform",
		"steering", "sleepTickData", "stateTickData", "horn", "burnoutInput", "transformTickData", "burnoutTickData", "vehicleSeatsModel", "engine", null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null
	})]
	public abstract class CarControllerApplyCarInputByDriverSystem : System<ValueTuple<PhysicsBodyId, CarDriveInputModel, CarSteeringInputModel, CarHandBrakeInputModel, IPrimitiveModel<CarMoveInputDescription>, CarControlOwnerModel, IPrimitiveModel<bool>, ValueTuple<CarDescription, VelocityModel, VehicleTransformModel, CarSteeringModel, VehicleSleepTickDataModel, CarStateTickDataModel, IPrimitiveModel<bool>, ValueTuple<CarBurnoutInputModel, VehicleTransformTickDataModel, CarBurnoutTickDataModel, VehicleSeatsModel, VehicleEngineModel>>>>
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
}
