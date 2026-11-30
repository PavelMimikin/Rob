using System.Numerics;
using Models.References.Car;
using Models.References.Colliders;

namespace Models.Models.PlotVehicleModelAdapter
{
	public class PlotCarModelAdapter : IPlotVehicleModelAdapter<CarDescription>
	{
		public CollidersDescription GetVehicleGarageSlotColliders(CarDescription vehicle)
		{
			return null;
		}

		public Vector3 GetTrunkLocalPosition(CarDescription vehicle)
		{
			return default(Vector3);
		}

		public float GetVerticalDistanceFromPivotToGroundInRest(CarDescription vehicle)
		{
			return 0f;
		}

		public bool HasTrunk(CarDescription vehicle)
		{
			return false;
		}
	}
}
