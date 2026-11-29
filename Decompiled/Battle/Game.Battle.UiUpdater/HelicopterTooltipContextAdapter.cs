using System.Collections.Generic;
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

namespace Game.Battle.UiUpdater;

public class HelicopterTooltipContextAdapter : ITooltipContextAdapter
{
	private HelicopterDescription _description;

	private readonly GlobalScreenContent _globalScreenContent;

	private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

	private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions;

	public LocalizedString Name => null;

	public RarityItem Rarity => RarityItem.NoRare;

	public LocalizedString Description => null;

	public string Type => null;

	public bool IsDurabilityStatActive => false;

	public bool IsCumulativeProgressActive => false;

	public bool IsVehicleActive => false;

	public bool IsVehicleUpgrade => false;

	public bool IsFurnitureActive => false;

	public bool IsCostActive => false;

	public Money Cost { get; }

	public LocalizedString CostText => null;

	public string Durability => null;

	public bool IsArmorStatActive => false;

	public string ArmorStatText => null;

	public float ArmorBar => 0f;

	public int ArmorSegmentCount => 0;

	public (int current, int max) CumulativeProgress { get; }

	public TooltipContextVehicle VehicleStats { get; private set; }

	public VehicleCharacteristicTooltipData UpgradeStats { get; }

	public FurnitureTooltipData FurnitureStats => null;

	public IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings { get; }

	public IWeaponDamage WeaponDamageDescription => null;

	public bool IsShowSplitHint => false;

	public bool IsShowBackHint => false;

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
		level = default;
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
