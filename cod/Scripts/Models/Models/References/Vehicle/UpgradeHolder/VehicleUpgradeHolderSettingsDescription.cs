using Models.References.Car;

namespace Models.References.Vehicle.UpgradeHolder
{
	public static class VehicleUpgradeHolderSettingsDescription
	{
		public static int GetVehicleHoodEntityId(CarDescription carDescription, int vehicleEntityId)
		{
			return 0;
		}

		public static int GetVehicleUndercarriageEntityId(CarDescription carDescription, int vehicleEntityId)
		{
			return 0;
		}

		public static int GetPlotVehicleHoodEntityId(int plotVehicleEntityId)
		{
			return 0;
		}

		public static int GetPlotVehicleUndercarriageEntityId(int plotVehicleEntityId)
		{
			return 0;
		}

		private static int GetLiveVehicleUpgradeHolderOffset(CarDescription carDescription)
		{
			return 0;
		}

		private static int GetTrunkCargoSlotsCount(CarDescription carDescription)
		{
			return 0;
		}
	}
}
