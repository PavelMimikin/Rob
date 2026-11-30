using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Car;
using Models.Models.Request;
using Models.Models.WorldModel.TeleportWorld;
using Models.Models.WorldModel.VehiclesWorld;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "request", "Position", "Orientation", "LinearVelocity", "AngularVelocity" })]
	public class TeleportVehicleSystem : System<ValueTuple<int, RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>>>>
	{
		private readonly VehiclesWorldModel _vehicles;

		private readonly TeleportWorldModel _teleportWorldModel;

		public TeleportVehicleSystem(VehiclesWorldModel vehicles, TeleportWorldModel teleportWorldModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void HandleCarTeleport(CarModel car)
		{
		}
	}
}
