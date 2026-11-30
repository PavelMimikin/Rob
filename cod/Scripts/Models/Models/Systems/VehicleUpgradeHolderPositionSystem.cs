using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.InteractPosition;
using Models.Models.VehicleTransform;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "hoodLocalPosition", "undercarriageLocalPosition", "vehicleTransformModel", "vehicleHoodPositionModel", "vehicleUndercarriagePositionModel" })]
	public class VehicleUpgradeHolderPositionSystem : System<ValueTuple<int, Vector3, Vector3, VehicleTransformModel, InteractPositionModel, InteractPositionModel>>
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
}
