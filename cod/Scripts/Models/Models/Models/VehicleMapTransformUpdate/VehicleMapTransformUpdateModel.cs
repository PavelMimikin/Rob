using Models.Models.LocationBounds;
using Models.Models.VehicleMapTransform;
using Models.Models.VehicleTransform;

namespace Models.Models.VehicleMapTransformUpdate
{
	public class VehicleMapTransformUpdateModel
	{
		private readonly LocationBoundsModel _locationBoundsModel;

		public VehicleMapTransformUpdateModel(LocationBoundsModel locationBoundsModel)
		{
		}

		public void UpdateVehicleMapTransform(VehicleTransformModel vehicleTransformModel, VehicleMapTransformModel vehicleMapTransformModel)
		{
		}

		public void CalculateVehicleMapTransformParams(VehicleTransformModel vehicleTransformModel, out int x, out int z)
		{
			x = default(int);
			z = default(int);
		}
	}
}
