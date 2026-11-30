using ClientCore.Models.VehiclesCollisionsModel;
using Framework.Ecs.System;
using Framework.Ecs.Tick;

namespace ClientCore.Systems
{
	public class ClearVehiclesCollisionSystem : IUpdateSystem
	{
		private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel;

		public ClearVehiclesCollisionSystem(IVehiclesCollisionsModel vehiclesCollisionsModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
