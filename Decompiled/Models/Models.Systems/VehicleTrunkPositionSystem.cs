using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.VehicleTransform;
using Models.Models.VehicleTrunkPosition;
using Models.Models.WorldTickData;

namespace Models.Systems;

public class VehicleTrunkPositionSystem : System<(int id, bool hasTrunk, bool canRefillCopAmmo, Vector3 trunkLocalPosition, VehicleTransformModel vehicleTransformModel, VehicleTrunkPositionModel vehicleTrunkPositionModel)>
{
	private readonly WorldTickData _worldTickData;

	public VehicleTrunkPositionSystem(WorldTickData worldTickData)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
