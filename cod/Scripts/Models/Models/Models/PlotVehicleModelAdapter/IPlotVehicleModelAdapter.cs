using System.Numerics;
using Models.References.Colliders;

namespace Models.Models.PlotVehicleModelAdapter
{
	public interface IPlotVehicleModelAdapter<in T>
	{
		CollidersDescription GetVehicleGarageSlotColliders(T vehicle);

		Vector3 GetTrunkLocalPosition(T vehicle);

		float GetVerticalDistanceFromPivotToGroundInRest(T vehicle);

		bool HasTrunk(T vehicle);
	}
}
