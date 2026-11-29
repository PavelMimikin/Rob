using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Cash.Models.References;

[BinarySerializable]
public class CashConfig
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public int MaxCashAmountToTakeMoneyWorkbench { get; }

	public int MaxCashAmountToTakeCargoExchanger { get; }

	public int MaxCashAmountToTakeSettlementCash { get; }

	public int MaxCashAmountToTakeCashLootNode { get; }

	public int MaxCashAmountToTakeCharacterLaundering { get; }

	public long TakeCashMoneyWorkbenchTime { get; }

	public long TakeCashCargoExchangerTime { get; }

	public long TakeCashSettlementCashTime { get; }

	public long TakeCashLootNodeTime { get; }

	public long TakeCashCharacterLaunderingTime { get; }

	public InventoryItemDescription Item => null;

	public CashConfig(Func<InventoryItemDescription> itemFunc, int maxCashAmountToTakeMoneyWorkbench, int maxCashAmountToTakeCargoExchanger, int maxCashAmountToTakeSettlementCash, int maxCashAmountToTakeCashLootNode, int maxCashAmountToTakeCharacterLaundering, long takeCashMoneyWorkbenchTime, long takeCashCargoExchangerTime, long takeCashSettlementCashTime, long takeCashLootNodeTime, long takeCashCharacterLaunderingTime)
	{
	}
}
