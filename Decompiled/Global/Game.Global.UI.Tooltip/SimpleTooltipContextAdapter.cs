using System.Collections.Generic;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.Tooltip;

public class SimpleTooltipContextAdapter : ITooltipContextAdapter
{
	private SimpleTooltipContext _context;

	public LocalizedString Name => null;

	public RarityItem Rarity => RarityItem.NoRare;

	public LocalizedString Description => null;

	public string Type => null;

	public bool IsCumulativeProgressActive => false;

	public bool IsCostActive => false;

	public Money Cost => default;

	public LocalizedString CostText => null;

	public bool IsArmorStatActive => false;

	public string ArmorStatText => null;

	public float ArmorBar => 0f;

	public int ArmorSegmentCount => 0;

	public (int current, int max) CumulativeProgress => default;

	public IWeaponDamage WeaponDamageDescription => null;

	public bool IsShowSplitHint => false;

	public bool IsShowBackHint => false;

	public bool IsFurnitureActive => false;

	public bool IsVehicleActive => false;

	public bool IsVehicleUpgrade => false;

	public bool IsDurabilityStatActive => false;

	public string Durability => null;

	public TooltipContextVehicle VehicleStats => default;

	public VehicleCharacteristicTooltipData UpgradeStats => null;

	public FurnitureTooltipData FurnitureStats => null;

	public IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings { get; }

	public void Set(SimpleTooltipContext context)
	{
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
