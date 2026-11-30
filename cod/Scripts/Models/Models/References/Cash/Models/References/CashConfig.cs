using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Cash.Models.References
{
	[BinarySerializable]
	public class CashConfig
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCashAmountToTakeMoneyWorkbench_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCashAmountToTakeCargoExchanger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCashAmountToTakeSettlementCash_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCashAmountToTakeCashLootNode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCashAmountToTakeCharacterLaundering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeCashMoneyWorkbenchTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeCashCargoExchangerTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeCashSettlementCashTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeCashLootNodeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeCashCharacterLaunderingTime_003Ek__BackingField;

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public int MaxCashAmountToTakeMoneyWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCashAmountToTakeMoneyWorkbench_003Ek__BackingField;
			}
		}

		public int MaxCashAmountToTakeCargoExchanger
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCashAmountToTakeCargoExchanger_003Ek__BackingField;
			}
		}

		public int MaxCashAmountToTakeSettlementCash
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCashAmountToTakeSettlementCash_003Ek__BackingField;
			}
		}

		public int MaxCashAmountToTakeCashLootNode
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCashAmountToTakeCashLootNode_003Ek__BackingField;
			}
		}

		public int MaxCashAmountToTakeCharacterLaundering
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCashAmountToTakeCharacterLaundering_003Ek__BackingField;
			}
		}

		public long TakeCashMoneyWorkbenchTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashMoneyWorkbenchTime_003Ek__BackingField;
			}
		}

		public long TakeCashCargoExchangerTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashCargoExchangerTime_003Ek__BackingField;
			}
		}

		public long TakeCashSettlementCashTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashSettlementCashTime_003Ek__BackingField;
			}
		}

		public long TakeCashLootNodeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashLootNodeTime_003Ek__BackingField;
			}
		}

		public long TakeCashCharacterLaunderingTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashCharacterLaunderingTime_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public CashConfig(Func<InventoryItemDescription> itemFunc, int maxCashAmountToTakeMoneyWorkbench, int maxCashAmountToTakeCargoExchanger, int maxCashAmountToTakeSettlementCash, int maxCashAmountToTakeCashLootNode, int maxCashAmountToTakeCharacterLaundering, long takeCashMoneyWorkbenchTime, long takeCashCargoExchangerTime, long takeCashSettlementCashTime, long takeCashLootNodeTime, long takeCashCharacterLaunderingTime)
		{
		}
	}
}
