using System.Numerics;
using Models.References.Colliders;
using Models.References.Helicopter;

namespace Models.Models.PlotVehicleModelAdapter
{
	public class PlotHelicopterModelAdapter : IPlotVehicleModelAdapter<HelicopterDescription>
	{
		public CollidersDescription GetVehicleGarageSlotColliders(HelicopterDescription vehicle)
		{
			return null;
		}

		public Vector3 GetTrunkLocalPosition(HelicopterDescription vehicle)
		{
			return default(Vector3);
		}

		public float GetVerticalDistanceFromPivotToGroundInRest(HelicopterDescription vehicle)
		{
			return 0f;
		}

		public bool HasTrunk(HelicopterDescription vehicle)
		{
			return false;
		}
	}
}
