using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Car;
using Models.Models.Request;
using Models.Models.WorldModel.TeleportWorld;
using Models.Models.WorldModel.VehiclesWorld;

namespace Models.Systems;

public class TeleportVehicleSystem : System<(int id, RequestModel<(Vector3 Position, Quaternion Orientation, Vector3 LinearVelocity, Vector3 AngularVelocity)> request)>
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
