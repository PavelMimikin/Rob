using System.Numerics;

namespace Models.Models.PlotVehicleTransformModel
{
	public interface IPlotVehicleTransformModel
	{
		Vector3 SlotPosition { get; }

		Quaternion SlotOrientation { get; }

		Vector3 GetVehiclePivotPosition();

		Vector3 GetVehicleTrunkPosition();
	}
}
