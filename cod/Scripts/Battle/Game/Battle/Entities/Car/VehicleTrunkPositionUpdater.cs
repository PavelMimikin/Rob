using System.Numerics;
using Models.Models.VehicleTransform;
using Models.Models.VehicleTrunkPosition;

namespace Game.Battle.Entities.Car
{
	public class VehicleTrunkPositionUpdater : LODUpdater
	{
		private readonly VehicleTransformModel _transform;

		private readonly VehicleTrunkPositionModel _trunkPositionModel;

		private readonly Vector3 _trunkLocalPosition;

		public VehicleTrunkPositionUpdater(VehicleTransformModel transform, VehicleTrunkPositionModel trunkPositionModel, Vector3 trunkLocalPosition)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
