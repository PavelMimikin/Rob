using System.Collections.Generic;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.CargoInventorySlot;
using Models.References.Cargo;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater;

public class CargoTooltipContextAdapter : ITooltipContextAdapter
{
	private readonly CargoViewDescriptions _cargoViewDescriptions;

	private CargoDescription _cargoDescription;

	private CargoInventorySlotModel _cargoSlotModel;

	public LocalizedString Name => null;

	public RarityItem Rarity => RarityItem.NoRare;

	public LocalizedString Description => null;

	public string Type => null;

	public bool IsDurabilityStatActive => false;

	public bool IsCumulativeProgressActive => false;

	public bool IsVehicleUpgrade => false;

	public bool IsFurnitureActive => false;

	public bool IsCostActive => false;

	public bool IsVehicleActive => false;

	public bool IsArmorStatActive => false;

	public string ArmorStatText => null;

	public float ArmorBar => 0f;

	public int ArmorSegmentCount => 0;

	public (int current, int max) CumulativeProgress => default;

	public VehicleCharacteristicTooltipData UpgradeStats => null;

	public TooltipContextVehicle VehicleStats => default;

	public IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings { get; }

	public IWeaponDamage WeaponDamageDescription => null;

	public bool IsShowSplitHint => false;

	public bool IsShowBackHint => false;

	public FurnitureTooltipData FurnitureStats => null;

	public Money Cost => default;

	public LocalizedString CostText => null;

	public string Durability => null;

	public CargoTooltipContextAdapter(CargoViewDescriptions cargoViewDescriptions)
	{
	}

	public void Set(CargoInventorySlotModel cargoSlotModel)
	{
	}

	public bool TryGetRequiredAuthorityLevel(out int level)
	{
		level = default;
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
