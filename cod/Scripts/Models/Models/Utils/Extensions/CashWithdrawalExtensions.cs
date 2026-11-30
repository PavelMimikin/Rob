using Models.Models.BattleCharacter;
using Models.Models.CashWithdrawal;
using Models.Models.WorldEntities;
using Models.References.Battle;
using Models.References.CashWithdrawal;

namespace Models.Utils.Extensions
{
	public static class CashWithdrawalExtensions
	{
		public static bool IsValidByNpc(BattleCharacterModel player, WorldEntitiesModel worldEntitiesModel, LocationCashWithdrawalDescription cashWithdrawal)
		{
			return false;
		}

		public static bool IsValidByContainer(WorldEntitiesModel worldEntitiesModel, PlayerRoleDescription roleDescription, LocationCashWithdrawalDescription cashWithdrawal)
		{
			return false;
		}

		public static bool IsValidByPlayer(BattleCharacterModel characterModel)
		{
			return false;
		}

		public static CashWithdrawalEventModel GetEventToggleModel(LocationCashWithdrawalDescription cashWithdrawal, WorldEntitiesModel worldEntitiesModel)
		{
			return null;
		}
	}
}
