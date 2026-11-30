using Game.Global.Party;
using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.VehicleOwner;

public static class AccessVehicleRules
{
	public static bool HasVehicleAccess(long publicId, VehicleOwnerModel vehicleOwnerModel, PartyModel partyModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel)
	{
		return false;
	}

	public static bool IsOwnerVehicle(long publicId, VehicleOwnerModel vehicleOwnerModel)
	{
		return false;
	}
}
