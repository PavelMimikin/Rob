using System;
using System.Numerics;
using Models.Models.LocationPlotSpots;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class PlotRentSignExtensions
	{
		public static ValueTuple<Vector3, Quaternion> GetRentSignPositionAndOrientation(OrientedPoint spotPoint)
		{
			return default(ValueTuple<Vector3, Quaternion>);
		}

		public static Vector3 GetRentSignPosition(int spotIndex, LocationPlotSpotsModel locationPlotSpotsModel)
		{
			return default(Vector3);
		}

		public static Vector3 GetRentSignPosition(OrientedPoint spotPoint)
		{
			return default(Vector3);
		}

		public static Vector3 GetRentSignPosition(Vector3 plotPosition, Quaternion plotOrientation)
		{
			return default(Vector3);
		}

		private static OrientedPoint GetPlotSpotPoint(int spotIndex, LocationPlotSpotsModel locationPlotSpotsModel)
		{
			return null;
		}
	}
}
