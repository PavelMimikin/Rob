using System.Collections.Generic;
using Game.Battle.Car;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global.Inventory;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.Realm;
using Models.Models.SettlementBonus;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater;

public class InventoryTooltipContextAdapter : ITooltipContextAdapter
{
	private IItemMoveContext _context;

	private InventoryItemDescription _copUpgradeInventoryItem;

	private readonly InventoryItemViewDescriptions _itemViewDescriptions;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly GlobalScreenContent _globalScreenContent;

	private readonly BattleScreenContent _battleScreenContent;

	private readonly CarViewDescriptions _carViewDescriptions;

	private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

	private readonly CurrentInventoryModel _currentInventoryModel;

	private readonly SettlementBonusModel _settlementBonusModel;

	private readonly Text<int> _lockOnLocationHint;

	private readonly Text<int> _lockOnLocationHintShirt;

	private readonly Text _lockByVendorHint;

	private readonly RealmVersion _realmVersion;

	private readonly List<(string StatName, string StatValue, bool Enabled)> _itemStatsStrings;

	public LocalizedString Name => null;

	public RarityItem Rarity => RarityItem.NoRare;

	public LocalizedString Description => null;

	public string Type => null;

	public bool IsDurabilityStatActive => false;

	public bool IsCumulativeProgressActive => false;

	public string Durability => null;

	public bool IsVehicleUpgrade => false;

	public bool IsFurnitureActive => false;

	public bool IsCostActive => false;

	public (int current, int max) CumulativeProgress => default;

	public bool IsVehicleActive => false;

	public bool IsArmorStatActive => false;

	public string ArmorStatText => null;

	public float ArmorBar => 0f;

	public int ArmorSegmentCount => 0;

	public Money Cost => default;

	public LocalizedString CostText => null;

	public FurnitureTooltipData FurnitureStats => null;

	public VehicleCharacteristicTooltipData UpgradeStats => null;

	public TooltipContextVehicle VehicleStats => default;

	public IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings => null;

	public IWeaponDamage WeaponDamageDescription => null;

	public bool IsShowSplitHint => false;

	public bool IsShowBackHint => false;

	public InventoryTooltipContextAdapter(IBattleEntitiesModel battleEntitiesModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, CurrentInventoryModel currentInventoryModel, SettlementBonusModel settlementBonusModel, RealmVersion realmVersion)
	{
	}

	public void Set(IItemMoveContext context)
	{
	}

	public bool TryGetWarnings(out IText warning1, out IText warning2)
	{
		warning1 = null;
		warning2 = null;
		return false;
	}

	public void GetLocationLockLevelHint(out bool isLocked, out int locationLevel)
	{
		isLocked = default;
		locationLevel = default;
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
		level = default;
		return false;
	}
}
