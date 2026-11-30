using System.Collections.Generic;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Car;
using Models.Models.Helicopter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

namespace Models.Systems
{
	public class PhysicsDebugClientNotPredictedVehiclesSpringStateSystem : IUpdateSystem
	{
		private readonly List<CarModel> _notPredictedCars;

		private readonly List<HelicopterModel> _notPredictedHelicopters;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public PhysicsDebugClientNotPredictedVehiclesSpringStateSystem(List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
