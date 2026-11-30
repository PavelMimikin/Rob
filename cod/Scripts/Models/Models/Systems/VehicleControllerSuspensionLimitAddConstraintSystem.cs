using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "suspensionSettings", "transformTickData", "linksTickData", "sleepTickData", "wheels", "groundTickData", "linkTickData", "suspensionLimitTickData" })]
	public class VehicleControllerSuspensionLimitAddConstraintSystem : System<ValueTuple<PhysicsBodyId, VehicleSuspensionSettingsModel, VehicleTransformTickDataModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple<VehicleWheelGroundTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelSuspensionLimitTickDataModel>[]>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public VehicleControllerSuspensionLimitAddConstraintSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
