using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.CargoInventorySlot;
using Models.References.Cargo;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater
{
	public class CargoTooltipContextAdapter : ITooltipContextAdapter
	{
		private readonly CargoViewDescriptions _cargoViewDescriptions;

		private CargoDescription _cargoDescription;

		private CargoInventorySlotModel _cargoSlotModel;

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

		[TupleElementNames(new string[] { "current", "max" })]
		public ValueTuple<int, int> CumulativeProgress
		{
			get
			{
				return default(ValueTuple<int, int>);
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

		public FurnitureTooltipData FurnitureStats
		{
			get
			{
				return null;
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

		public string Durability
		{
			get
			{
				return null;
			}
		}

		public CargoTooltipContextAdapter(CargoViewDescriptions cargoViewDescriptions)
		{
		}

		public void Set(CargoInventorySlotModel cargoSlotModel)
		{
		}

		public bool TryGetRequiredAuthorityLevel(out int level)
		{
			level = default(int);
			return false;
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

		public bool TryGetWarnings(out IText warning1, out IText warning2)
		{
			warning1 = null;
			warning2 = null;
			return false;
		}
	}
}
