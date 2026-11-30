using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.Inventory;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.Tooltip
{
	public class SimpleInventoryTooltipContextAdapter : ITooltipContextAdapter
	{
		private readonly InventoryItemViewDescriptions _itemViewDescriptions;

		protected readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions;

		private bool _hideInventoryItemCost;

		protected InventoryItemDescription _description;

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		protected readonly List<ValueTuple<string, string, bool>> _itemStatsStrings;

		[CompilerGenerated]
		private readonly TooltipContextVehicle _003CVehicleStats_003Ek__BackingField;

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

		[TupleElementNames(new string[] { "current", "max" })]
		public ValueTuple<int, int> CumulativeProgress
		{
			get
			{
				return default(ValueTuple<int, int>);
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

		public virtual bool IsVehicleActive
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

		public virtual TooltipContextVehicle VehicleStats
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleStats_003Ek__BackingField;
			}
		}

		public virtual VehicleCharacteristicTooltipData UpgradeStats
		{
			get
			{
				return null;
			}
		}

		public bool IsFurnitureActive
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

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		public virtual IReadOnlyList<ValueTuple<string, string, bool>> ItemStatsStrings
		{
			get
			{
				return null;
			}
		}

		public SimpleInventoryTooltipContextAdapter(InventoryItemViewDescriptions itemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions)
		{
		}

		public void Set(InventoryItemDescription description, bool hideInventoryItemCost)
		{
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
	}
}
