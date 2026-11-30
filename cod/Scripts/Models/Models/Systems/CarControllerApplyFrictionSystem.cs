using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CarTireFrictionSettings;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "tireFrictionSettings", "linksTickData", "sleepTickData", "wheels", "wheelGroundTickData", "wheelLinkTickData", "wheelFrictionTickData" })]
	public class CarControllerApplyFrictionSystem : System<ValueTuple<PhysicsBodyId, CarTireFrictionSettingsModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple<VehicleWheelGroundTickDataModel, VehicleWheelLinkTickDataModel, CarWheelFrictionTickDataModel>[]>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public CarControllerApplyFrictionSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
