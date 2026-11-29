using Models.References.Cash.Models.References;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cash;

public static class CashConfigs
{
	public static CashConfig Default { get; }

	private static CashConfig New(InventoryItemDescription item, int maxCashAmountToTakeMoneyWorkbench, int maxCashAmountToTakeCargoExchanger, int maxCashAmountToTakeSettlementCash, int maxCashAmountToTakeCashLootNode, int maxCashAmountToTakeCharacterLaundering, long takeCashMoneyWorkbenchTime, long takeCashCargoExchangerTime, long takeCashSettlementCashTime, long takeCashLootNodeTime, long takeCashCharacterLaunderingTime)
	{
		return null;
	}
}
