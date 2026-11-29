using System.Collections.Generic;
using Game.Global.Inventory;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.Tooltip;

public class SimpleInventoryTooltipContextAdapter : ITooltipContextAdapter
{
	private readonly InventoryItemViewDescriptions _itemViewDescriptions;

	protected readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions;

	private bool _hideInventoryItemCost;

	protected InventoryItemDescription _description;

	protected readonly List<(string StatName, string StatValue, bool Enabled)> _itemStatsStrings;

	public LocalizedString Name => null;

	public RarityItem Rarity => RarityItem.NoRare;

	public LocalizedString Description => null;

	public string Type => null;

	public bool IsCumulativeProgressActive => false;

	public bool IsCostActive => false;

	public (int current, int max) CumulativeProgress => default;

	public bool IsArmorStatActive => false;

	public string ArmorStatText => null;

	public float ArmorBar => 0f;

	public int ArmorSegmentCount => 0;

	public Money Cost => default;

	public LocalizedString CostText => null;

	public virtual bool IsVehicleActive => false;

	public bool IsVehicleUpgrade => false;

	public bool IsDurabilityStatActive => false;

	public string Durability => null;

	public virtual TooltipContextVehicle VehicleStats { get; }

	public virtual VehicleCharacteristicTooltipData UpgradeStats => null;

	public bool IsFurnitureActive => false;

	public FurnitureTooltipData FurnitureStats => null;

	public IWeaponDamage WeaponDamageDescription => null;

	public bool IsShowSplitHint => false;

	public bool IsShowBackHint => false;

	public virtual IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings => null;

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
		level = default;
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
