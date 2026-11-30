using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.Helicopter;
using Game.Common;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater
{
	public class HelicopterTooltipContextAdapter : ITooltipContextAdapter
	{
		private HelicopterDescription _description;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions;

		[CompilerGenerated]
		private readonly Money _003CCost_003Ek__BackingField;

		[TupleElementNames(new string[] { "current", "max" })]
		[CompilerGenerated]
		private readonly ValueTuple<int, int> _003CCumulativeProgress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleCharacteristicTooltipData _003CUpgradeStats_003Ek__BackingField;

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

		public bool IsFurnitureActive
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
			[CompilerGenerated]
			get
			{
				return _003CCost_003Ek__BackingField;
			}
		}

		public LocalizedString CostText
		{
			get
			{
				return null;
			}
		}

		public string Durability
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
			[CompilerGenerated]
			get
			{
				return _003CCumulativeProgress_003Ek__BackingField;
			}
		}

		public TooltipContextVehicle VehicleStats { get; private set; }

		public VehicleCharacteristicTooltipData UpgradeStats
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradeStats_003Ek__BackingField;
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

		public HelicopterTooltipContextAdapter(GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
		{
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

		public void Set(HelicopterDescription description, VehicleTooltipOptions options = VehicleTooltipOptions.None)
		{
		}
	}
}
