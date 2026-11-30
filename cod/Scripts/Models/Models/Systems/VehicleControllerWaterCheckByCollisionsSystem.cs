using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleTransform;
using Models.Models.VehicleWater;
using Models.Physics.PhysicsBodies;
using Models.References.Vehicle.Water;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "bodyId", "transform", "drownPointsDescription", "water", "waterTickData", "sleepTickData", "isServerOrFullPrediction" })]
	public class VehicleControllerWaterCheckByCollisionsSystem : System<ValueTuple<PhysicsBodyId, VehicleTransformModel, VehicleDrownPointsDescription, VehicleWaterModel, VehicleWaterTickDataModel, VehicleSleepTickDataModel, bool>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly List<PhysicsBodyId> _touchingBodiesResult;

		public VehicleControllerWaterCheckByCollisionsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private VehicleWaterStateDescription CalculateNewState(VehicleWaterStateDescription oldState, Span<float> transformMatrix, VehicleDrownPointsDescription drownPointsDescription, float waterSurfacePlaneDistance)
		{
			return null;
		}

		private void SetVehicleWaterState(VehicleWaterModel water, VehicleWaterTickDataModel waterTickData, VehicleWaterStateDescription value, bool isServerOrFullPrediction)
		{
		}
	}
}
