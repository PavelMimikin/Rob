using System.Collections.Generic;
using Models.Models.Vehicle;

namespace Models.Models.OwnedVehicles
{
	public class OwnedVehiclesModel
	{
		private readonly Dictionary<long, VehicleModel> _vehicles;

		public bool TryGetVehicle(long publicId, out VehicleModel vehicleModel)
		{
			vehicleModel = null;
			return false;
		}

		public void AddVehicle(VehicleModel vehicleModel)
		{
		}

		public void RemoveVehicle(VehicleModel vehicleModel)
		{
		}
	}
}
