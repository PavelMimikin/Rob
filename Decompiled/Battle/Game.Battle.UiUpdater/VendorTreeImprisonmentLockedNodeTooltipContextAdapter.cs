using System.Collections.Generic;
using Game.Battle.VendorTree;
using Game.Global.Models;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.VendorTree;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater;

public class VendorTreeImprisonmentLockedNodeTooltipContextAdapter : ITooltipContextAdapter
{
	private readonly RegionUserModel _regionUserModel;

	private readonly VendorTreeNodeViewDescriptionsVersions _vendorTreeNodeViewDescriptionsVersions;

	private readonly Text<int> _lockedByImprisonmentYears;

	private VendorTreeNodeDescription _description;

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

	public VendorTreeImprisonmentLockedNodeTooltipContextAdapter(RegionUserModel regionUserModel, BattleScreenContent battleScreenContent)
	{
	}

	public void Set(VendorTreeNodeDescription description)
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
