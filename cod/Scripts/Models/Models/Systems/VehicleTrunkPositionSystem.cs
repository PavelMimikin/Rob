using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.VehicleTransform;
using Models.Models.VehicleTrunkPosition;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "hasTrunk", "canRefillCopAmmo", "trunkLocalPosition", "vehicleTransformModel", "vehicleTrunkPositionModel" })]
	public class VehicleTrunkPositionSystem : System<ValueTuple<int, bool, bool, Vector3, VehicleTransformModel, VehicleTrunkPositionModel>>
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
}
