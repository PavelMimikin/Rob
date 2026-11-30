using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.ClanBattleVehicleTeamOwner;
using Models.Models.Helicopter;
using Models.Models.Parties;
using Models.Models.PartyVehicleOwner;
using Models.Models.PrimitiveModel;
using Models.Models.Vehicle;
using Models.Models.VehicleOwner;
using Models.Models.VehicleWater;
using Models.Models.WorldEntities;
using Models.Models.WorldModel.VehiclesWorld;
using Models.References;
using Models.References.Battle;
using Models.References.Vehicle;

namespace Models.Utils.Extensions.Vehicles
{
	public static class VehicleInteractExtensions
	{
		public static bool IsVehicleUnowned(IPrimitiveModel<bool> vehicleIsUnowned)
		{
			return false;
		}

		public static bool IsVehicleGroupAvailableForRole(PlayerRoleDescription role, VehicleGroupType vehicleGroupType)
		{
			return false;
		}

		public static bool IsVehicleFriendly(IParties parties, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, int characterEntityId, long characterPublicId, VehicleOwnerModel vehicleCharacterOwner, PartyVehicleOwnerModel vehiclePartyOwner, ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwner)
		{
			return false;
		}

		private static bool IsSelfOwner(long characterPublicId, VehicleOwnerModel vehicleCharacterOwner)
		{
			return false;
		}

		private static bool IsPartyTeammateVehicle(IParties parties, int characterEntityId, PartyVehicleOwnerModel vehiclePartyOwner)
		{
			return false;
		}

		private static bool IsPartyVehicle(IParties parties, int characterEntityId, string vehiclePartyOwnerId)
		{
			return false;
		}

		private static bool IsClanBattleTeammateVehicle(BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, int characterEntityId, VehicleOwnerModel vehicleCharacterOwner, ClanBattleVehicleTeamOwnerModel clanBattleVehicleTeamOwnerModel)
		{
			return false;
		}

		public static bool IsVehicleAvailableForInteraction(VehicleModel vehicle)
		{
			return false;
		}

		public static bool IsVehicleAvailableForInteraction(CarModel car)
		{
			return false;
		}

		public static bool IsVehicleAvailableForInteraction(HelicopterModel helicopter)
		{
			return false;
		}

		public static bool IsVehicleAvailableForInteraction(VehicleWaterModel water)
		{
			return false;
		}

		public static bool IsVehicleAvailableForInteraction(WorldEntitiesModel worldEntitiesModel, int vehicleEntityId)
		{
			return false;
		}

		public static bool IsVehicleAvailableForInteraction(VehiclesWorldModel vehicles, int vehicleEntityId)
		{
			return false;
		}

		public static bool IsBattleCharacterSpawnVehicleOnCooldown(BattleCharacterModel battleCharacter, long ts)
		{
			return false;
		}
	}
}
