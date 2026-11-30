using Models.Models.BattleCharacter;
using Models.Models.Realm;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.Realm;

namespace Models.Models.Buyer
{
	public static class BuyerRules
	{
		public static bool CanInteractWithBuyerBySector(SectorDescription locationSector, SectorDescription playerSelfSector)
		{
			return false;
		}

		public static float GetPlayerSellAdditiveModifier(BattleCharacterModel battleCharacter)
		{
			return 0f;
		}

		public static float GetLocationSellAdditiveModifier(SectorDescription sectorDescription, LocationDescription location, RealmVersion realmVersion)
		{
			return 0f;
		}

		public static void CalculateCashAmounts(int amount, float playerModifier, float battleModifier, out float bonusModifier, out int bonusCashAmount, out int totalCashAmount)
		{
			bonusModifier = default(float);
			bonusCashAmount = default(int);
			totalCashAmount = default(int);
		}

		public static float GetBonusModifier(float playerModifier, float battleModifier)
		{
			return 0f;
		}

		public static int GetCashAmountByModifier(int amount, float modifier)
		{
			return 0;
		}

		public static bool CanMoveItemToBuyerInventory(InventoryItemDescription item)
		{
			return false;
		}
	}
}
