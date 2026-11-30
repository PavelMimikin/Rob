using System.Collections.Generic;
using Models.Data.Vehicle;
using Models.Models.MapVehicle;
using Models.References.Vehicle;

namespace Models.Models.MapVehicles
{
	public class MapVehiclesModel
	{
		private readonly Dictionary<int, MapVehicleModel> _models;

		private readonly Queue<MapVehicleModel> _freeSlots;

		public MapVehiclesModel(MapVehiclesData mapVehiclesData)
		{
		}

		public bool Contains(int entityId)
		{
			return false;
		}

		public bool TryGet(int entityId, out MapVehicleModel model)
		{
			model = null;
			return false;
		}

		public MapVehicleModel Add(int entityId, VehicleTypeDescription vehicleType)
		{
			return null;
		}

		public void Remove(int entityId)
		{
		}
	}
}
