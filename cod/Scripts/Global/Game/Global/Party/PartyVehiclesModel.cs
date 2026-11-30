using Models.Data.Party;

namespace Game.Global.Party
{
	public class PartyVehiclesModel
	{
		private PartyVehiclesData _partyVehiclesData;

		public void SetData(PartyVehiclesData partyVehiclesData)
		{
		}

		public bool Contains(int vehicleEntityId)
		{
			return false;
		}

		public bool TryGetVehicleData(long publicId, out PartyVehicleData partyVehicleData)
		{
			partyVehicleData = null;
			return false;
		}
	}
}
