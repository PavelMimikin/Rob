using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class TierParams
	{
		[CompilerGenerated]
		private readonly bool _003CIsEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSectorSettlementsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanBattleBetMinAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLaunderingDirtyCashPerPeriodModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanBuySettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSettlementOwnerTaxBonusFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSettlementOwnerTaxBonusTo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSettlementWithoutOwnerTax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSettlementWithOwnerTax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSettlementPurchaseTax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSectorWithOwnerTax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemsPriceDescription> _003CPlotPriceFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemsPriceDescription> _003CSettlementPriceFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemsPriceDescription> _003CBuildingPriceForSettlementFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemsPriceDescription> _003CBuildingPriceForPlotFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemsPriceDescription> _003CLocalMovePlotPriceFunc_003Ek__BackingField;

		public bool IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEnabled_003Ek__BackingField;
			}
		}

		public int SectorSettlementsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorSettlementsCount_003Ek__BackingField;
			}
		}

		public int ClanBattleBetMinAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetMinAmount_003Ek__BackingField;
			}
		}

		public float LaunderingDirtyCashPerPeriodModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CLaunderingDirtyCashPerPeriodModifier_003Ek__BackingField;
			}
		}

		public bool CanBuySettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CCanBuySettlement_003Ek__BackingField;
			}
		}

		public int SettlementOwnerTaxBonusFrom
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementOwnerTaxBonusFrom_003Ek__BackingField;
			}
		}

		public int SettlementOwnerTaxBonusTo
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementOwnerTaxBonusTo_003Ek__BackingField;
			}
		}

		public float SettlementWithoutOwnerTax
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementWithoutOwnerTax_003Ek__BackingField;
			}
		}

		public float SettlementWithOwnerTax
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementWithOwnerTax_003Ek__BackingField;
			}
		}

		public float SettlementPurchaseTax
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementPurchaseTax_003Ek__BackingField;
			}
		}

		public float SectorWithOwnerTax
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorWithOwnerTax_003Ek__BackingField;
			}
		}

		public Func<InventoryItemsPriceDescription> PlotPriceFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotPriceFunc_003Ek__BackingField;
			}
		}

		public InventoryItemsPriceDescription PlotPrice
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemsPriceDescription> SettlementPriceFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementPriceFunc_003Ek__BackingField;
			}
		}

		public InventoryItemsPriceDescription SettlementPrice
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemsPriceDescription> BuildingPriceForSettlementFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingPriceForSettlementFunc_003Ek__BackingField;
			}
		}

		public InventoryItemsPriceDescription BuildingPriceForSettlement
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemsPriceDescription> BuildingPriceForPlotFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingPriceForPlotFunc_003Ek__BackingField;
			}
		}

		public InventoryItemsPriceDescription BuildingPriceForPlot
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemsPriceDescription> LocalMovePlotPriceFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalMovePlotPriceFunc_003Ek__BackingField;
			}
		}

		public InventoryItemsPriceDescription LocalMovePlotPrice
		{
			get
			{
				return null;
			}
		}

		public TierParams(bool isEnabled, int sectorSettlementsCount, int clanBattleBetMinAmount, float launderingDirtyCashPerPeriodModifier, bool canBuySettlement, int settlementOwnerTaxBonusFrom, int settlementOwnerTaxBonusTo, float settlementWithoutOwnerTax, float settlementWithOwnerTax, float settlementPurchaseTax, float sectorWithOwnerTax, Func<InventoryItemsPriceDescription> plotPriceFunc, Func<InventoryItemsPriceDescription> buildingPriceForPlotFunc, Func<InventoryItemsPriceDescription> settlementPriceFunc, Func<InventoryItemsPriceDescription> buildingPriceForSettlementFunc, Func<InventoryItemsPriceDescription> localMovePlotPriceFunc)
		{
		}
	}
}
