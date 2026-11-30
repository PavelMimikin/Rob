using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.Car;
using Models.Models.PlotCarModel;
using Models.Models.PlotVehicleTransformModel;
using Models.Models.VehicleTransform;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarUpgradesHolderExtensions
	{
		public static Vector3 GetCarHoodWorldPosition(CarModel carModel)
		{
			return default(Vector3);
		}

		public static Vector3 GetPlotCarHoodWorldPosition(IPlotCarModel plotCarModel)
		{
			return default(Vector3);
		}

		public static Vector3 GetCarUndercarriageWorldPosition(CarModel carModel)
		{
			return default(Vector3);
		}

		public static Vector3 GetPlotCarUndercarriageWorldPosition(IPlotCarModel plotCarModel)
		{
			return default(Vector3);
		}

		public static Vector3 GetCarTrunkWorldPosition(CarModel carModel)
		{
			return default(Vector3);
		}

		public static Vector3 GetPlotCarTrunkWorldPosition(IPlotCarModel plotCarModel)
		{
			return default(Vector3);
		}

		private static Vector3 GetCarHolderWorldPosition([In][IsReadOnly] ref Vector3 holderLocalPosition, VehicleTransformModel transformModel)
		{
			return default(Vector3);
		}

		private static Vector3 GetPlotCarHolderWorldPosition([In][IsReadOnly] ref Vector3 holderLocalPosition, IPlotVehicleTransformModel plotCarModel)
		{
			return default(Vector3);
		}

		private static Vector3 GetHolderWorldPosition([In][IsReadOnly] ref Vector3 holderLocalPosition, [In][IsReadOnly] ref Vector3 carPivotPosition, [In][IsReadOnly] ref Quaternion carPivotOrientation)
		{
			return default(Vector3);
		}
	}
}
