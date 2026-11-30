using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "waterTickData", "sleepTickData" })]
	public class VehicleControllerDrownedPhysicsDragSystem : System<ValueTuple<PhysicsBodyId, VehicleWaterTickDataModel, VehicleSleepTickDataModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public VehicleControllerDrownedPhysicsDragSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
