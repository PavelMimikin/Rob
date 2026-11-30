using System.Collections.Generic;

namespace Game.Battle
{
	public class VehicleOwnersModel
	{
		private readonly Dictionary<long, int> _entityIdByPublicId;

		public void AddVehicle(long ownerPublicId, int vehicleEntityId)
		{
		}

		public void RemoveVehicle(long ownerPublicId)
		{
		}

		public bool TryGet(long publicId, out int vehicleEntityId)
		{
			vehicleEntityId = default(int);
			return false;
		}
	}
}
