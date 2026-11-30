using ClientCore.Models.VehiclesCollisionsModel;
using Framework.Ecs.System;
using Framework.Ecs.Tick;

namespace ClientCore.Systems
{
	public class ClearVehicleBreakableCollidersCollisionSystem : IUpdateSystem
	{
		private readonly IVehicleCollisionsWithBreakableCollidersModel _vehicleCollisionsWithBreakableCollidersModel;

		public ClearVehicleBreakableCollidersCollisionSystem(IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
