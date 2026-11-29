using System.Collections.Generic;
using Models.Models.Party;
using Models.Models.PartyVehicle;
using Models.References.Vehicle;

namespace Models.Models.PartiesVehicles;

public class PartiesVehiclesModel
{
	private readonly Dictionary<int, (PartyModel Party, long PublicId, PartyVehicleModel PartyVehicle)> _registrationsByVehicleId;

	public PartyVehicleModel SetPartyVehicle(long publicId, int vehicleEntityId, VehicleTypeDescription vehicleType, PartyModel partyModel, out PartyModel previousParty)
	{
		previousParty = null;
		return null;
	}

	public bool RemovePartyVehicle(int vehicleEntityId, out PartyModel partyModel)
	{
		partyModel = null;
		return false;
	}

	public bool TryGetPartyVehicle(int vehicleId, out PartyVehicleModel partyVehicleModel)
	{
		partyVehicleModel = null;
		return false;
	}
}
