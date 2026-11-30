using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "controlOwner", "thrustInput", "engine", "tiltInput", "rotationInput", "sleepTickData", "vehicleSeatsModel", null })]
	public abstract class HelicopterControllerApplyHelicopterInputByDriverSystem : System<ValueTuple<PhysicsBodyId, HelicopterControlOwnerModel, HelicopterThrustInputModel, VehicleEngineModel, HelicopterTiltInputModel, HelicopterRotationInputModel, VehicleSleepTickDataModel, ValueTuple<VehicleSeatsModel>>>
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

		private ValueTuple<float, float> GetTiltInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling)
		{
			return default(ValueTuple<float, float>);
		}

		private float GetRotationInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling)
		{
			return 0f;
		}
	}
}
