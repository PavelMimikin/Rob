using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Game.Battle.Car;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.VendorTree;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.SettlementBonus;
using Models.References;
using Models.References.Inventory;
using Models.References.VendorTree;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater
{
	public class VendorTreeTooltipContextAdapter : ITooltipContextAdapter
	{
		private VendorTreeNodeDescription _description;

		private readonly InventoryItemViewDescriptions _itemViewDescriptions;

		private readonly BattleModeDescription _battleMode;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly INow _now;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly VendorTreeNodeViewDescriptionsVersions _vendorTreeNodeViewDescriptionsVersions;

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		private readonly List<ValueTuple<string, string, bool>> _itemStatsStrings;

		public LocalizedString Name
		{
			get
			{
				return null;
			}
		}

		public RarityItem Rarity
		{
			get
			{
				return RarityItem.NoRare;
			}
		}

		public LocalizedString Description
		{
			get
			{
				return null;
			}
		}

		public string Type
		{
			get
			{
				return null;
			}
		}

		public bool IsDurabilityStatActive
		{
			get
			{
				return false;
			}
		}

		public bool IsCumulativeProgressActive
		{
			get
			{
				return false;
			}
		}

		public string Durability
		{
			get
			{
				return null;
			}
		}

		public bool IsVehicleUpgrade
		{
			get
			{
				return false;
			}
		}

		public bool IsFurnitureActive
		{
			get
			{
				return false;
			}
		}

		[TupleElementNames(new string[] { "current", "max" })]
		public ValueTuple<int, int> CumulativeProgress
		{
			get
			{
				return default(ValueTuple<int, int>);
			}
		}

		public bool IsVehicleActive
		{
			get
			{
				return false;
			}
		}

		public bool IsArmorStatActive
		{
			get
			{
				return false;
			}
		}

		public string ArmorStatText
		{
			get
			{
				return null;
			}
		}

		public float ArmorBar
		{
			get
			{
				return 0f;
			}
		}

		public int ArmorSegmentCount
		{
			get
			{
				return 0;
			}
		}

		public bool IsCostActive
		{
			get
			{
				return false;
			}
		}

		public Money Cost
		{
			get
			{
				return default(Money);
			}
		}

		public LocalizedString CostText
		{
			get
			{
				return null;
			}
		}

		public FurnitureTooltipData FurnitureStats
		{
			get
			{
				return null;
			}
		}

		public VehicleCharacteristicTooltipData UpgradeStats
		{
			get
			{
				return null;
			}
		}

		public TooltipContextVehicle VehicleStats
		{
			get
			{
				return default(TooltipContextVehicle);
			}
		}

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		public IReadOnlyList<ValueTuple<string, string, bool>> ItemStatsStrings
		{
			get
			{
				return null;
			}
		}

		public IWeaponDamage WeaponDamageDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsShowSplitHint
		{
			get
			{
				return false;
			}
		}

		public bool IsShowBackHint
		{
			get
			{
				return false;
			}
		}

		public VendorTreeTooltipContextAdapter(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, SettlementBonusModel settlementBonusModel, INow now)
		{
		}

		public void Set(VendorTreeNodeDescription description)
		{
		}

		public bool TryGetWarnings(out IText warning1, out IText warning2)
		{
			warning1 = null;
			warning2 = null;
			return false;
		}

		public bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model)
		{
			model = null;
			return false;
		}

		public CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription()
		{
			return null;
		}

		public bool TryGetRequiredAuthorityLevel(out int level)
		{
			level = default(int);
			return false;
		}
	}
}
