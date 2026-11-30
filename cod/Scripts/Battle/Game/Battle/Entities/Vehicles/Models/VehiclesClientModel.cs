using System.Collections.Generic;

namespace Game.Battle.Entities.Vehicles.Models
{
	public class VehiclesClientModel
	{
		private readonly Dictionary<int, VehicleClientModel> _vehicles;

		public Dictionary<int, VehicleClientModel>.ValueCollection Values
		{
			get
			{
				return null;
			}
		}

		public VehicleClientModel this[int entityId]
		{
			get
			{
				return null;
			}
		}

		public bool TryGet(int entityId, out VehicleClientModel model)
		{
			model = null;
			return false;
		}

		public void Add(int entityId, VehicleClientModel model)
		{
		}

		public void Remove(int entityId)
		{
		}
	}
}
