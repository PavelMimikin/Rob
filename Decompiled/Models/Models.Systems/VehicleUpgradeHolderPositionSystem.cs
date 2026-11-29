using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.InteractPosition;
using Models.Models.VehicleTransform;
using Models.Models.WorldTickData;

namespace Models.Systems;

public class VehicleUpgradeHolderPositionSystem : System<(int id, Vector3 hoodLocalPosition, Vector3 undercarriageLocalPosition, VehicleTransformModel vehicleTransformModel, InteractPositionModel vehicleHoodPositionModel, InteractPositionModel vehicleUndercarriagePositionModel)>
{
	private readonly WorldTickData _worldTickData;

	public VehicleUpgradeHolderPositionSystem(WorldTickData worldTickData)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
