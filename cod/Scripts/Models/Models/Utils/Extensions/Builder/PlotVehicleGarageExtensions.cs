using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Models.Plot;
using Models.Models.PlotCarGarage;
using Models.Models.PlotVehicleModel;
using Models.References.Location;
using Models.References.Vehicle;

namespace Models.Utils.Extensions.Builder
{
	public static class PlotVehicleGarageExtensions
	{
		public static bool AreAllVehicleGaragesEmpty(PlotModel plotModel, VehicleTypeDescription vehicleType)
		{
			return false;
		}

		private static bool AreAllVehicleGaragesEmpty(IEnumerable<IPlotVehicleModel> plotVehicles)
		{
			return false;
		}

		public static bool TryGetPlotFirstEmptyVehicleSlot(PlotModel plotModel, VehicleTypeDescription vehicleType, out Vector3 spawnPosition, out Quaternion spawnOrientation, out float dirtyLevel)
		{
			spawnPosition = default(Vector3);
			spawnOrientation = default(Quaternion);
			dirtyLevel = default(float);
			return false;
		}

		private static bool TryGetPlotFirstEmptyVehicleSlot<TPlotVehicleSlotDescription, TVehicleDescription>(IEnumerable<IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription>> plotVehicles, out Vector3 spawnPosition, out Quaternion spawnOrientation, out float dirtyLevel)
		{
			spawnPosition = default(Vector3);
			spawnOrientation = default(Quaternion);
			dirtyLevel = default(float);
			return false;
		}

		public static ValueTuple<OrientedPoint, float> GetRentCarSpawnPointAndDirtyLevel(PlotCarGarageModel carGarageModel)
		{
			return default(ValueTuple<OrientedPoint, float>);
		}
	}
}
