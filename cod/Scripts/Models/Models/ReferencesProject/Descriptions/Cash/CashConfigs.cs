using System.Runtime.CompilerServices;
using Models.References.Cash.Models.References;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cash
{
	public static class CashConfigs
	{
		[CompilerGenerated]
		private static readonly CashConfig _003CDefault_003Ek__BackingField;

		public static CashConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static CashConfig New(InventoryItemDescription item, int maxCashAmountToTakeMoneyWorkbench, int maxCashAmountToTakeCargoExchanger, int maxCashAmountToTakeSettlementCash, int maxCashAmountToTakeCashLootNode, int maxCashAmountToTakeCharacterLaundering, long takeCashMoneyWorkbenchTime, long takeCashCargoExchangerTime, long takeCashSettlementCashTime, long takeCashLootNodeTime, long takeCashCharacterLaunderingTime)
		{
			return null;
		}
	}
}
