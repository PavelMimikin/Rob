using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.VendorTree;
using Game.Global.Models;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.VendorTree;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater
{
	public class VendorTreeImprisonmentLockedNodeTooltipContextAdapter : ITooltipContextAdapter
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly VendorTreeNodeViewDescriptionsVersions _vendorTreeNodeViewDescriptionsVersions;

		private readonly Text<int> _lockedByImprisonmentYears;

		private VendorTreeNodeDescription _description;

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		[CompilerGenerated]
		private readonly IReadOnlyList<ValueTuple<string, string, bool>> _003CItemStatsStrings_003Ek__BackingField;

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

		public bool IsCumulativeProgressActive
		{
			get
			{
				return false;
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

		[TupleElementNames(new string[] { "current", "max" })]
		public ValueTuple<int, int> CumulativeProgress
		{
			get
			{
				return default(ValueTuple<int, int>);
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

		public bool IsFurnitureActive
		{
			get
			{
				return false;
			}
		}

		public bool IsVehicleActive
		{
			get
			{
				return false;
			}
		}

		public bool IsVehicleUpgrade
		{
			get
			{
				return false;
			}
		}

		public bool IsDurabilityStatActive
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

		public TooltipContextVehicle VehicleStats
		{
			get
			{
				return default(TooltipContextVehicle);
			}
		}

		public VehicleCharacteristicTooltipData UpgradeStats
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

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		public IReadOnlyList<ValueTuple<string, string, bool>> ItemStatsStrings
		{
			[CompilerGenerated]
			get
			{
				return _003CItemStatsStrings_003Ek__BackingField;
			}
		}

		public VendorTreeImprisonmentLockedNodeTooltipContextAdapter(RegionUserModel regionUserModel, BattleScreenContent battleScreenContent)
		{
		}

		public void Set(VendorTreeNodeDescription description)
		{
		}

		public bool TryGetRequiredAuthorityLevel(out int level)
		{
			level = default(int);
			return false;
		}

		public bool TryGetWarnings(out IText warning1, out IText warning2)
		{
			warning1 = null;
			warning2 = null;
			return false;
		}

		private static int GetDisplayedRequiredYears(int requiredYears)
		{
			return 0;
		}

		public CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription()
		{
			return null;
		}

		public bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model)
		{
			model = null;
			return false;
		}
	}
}
