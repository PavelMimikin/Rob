using System.Collections.Generic;
using JetBrains.Annotations;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.Tooltip;

public interface ITooltipContextAdapter
{
	LocalizedString Name { get; }

	RarityItem Rarity { get; }

	LocalizedString Description { get; }

	string Type { get; }

	bool IsCumulativeProgressActive { get; }

	bool IsCostActive { get; }

	Money Cost { get; }

	LocalizedString CostText { get; }

	bool IsArmorStatActive { get; }

	string ArmorStatText { get; }

	float ArmorBar { get; }

	int ArmorSegmentCount { get; }

	(int current, int max) CumulativeProgress { get; }

	IWeaponDamage WeaponDamageDescription { get; }

	bool IsShowSplitHint { get; }

	bool IsShowBackHint { get; }

	bool IsFurnitureActive { get; }

	bool IsVehicleActive { get; }

	bool IsVehicleUpgrade { get; }

	bool IsDurabilityStatActive { get; }

	string Durability { get; }

	TooltipContextVehicle VehicleStats { get; }

	VehicleCharacteristicTooltipData UpgradeStats { get; }

	FurnitureTooltipData FurnitureStats { get; }

	IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings { get; }

	bool TryGetRequiredAuthorityLevel(out int level);

	bool TryGetWarnings([CanBeNull] out IText warning1, [CanBeNull] out IText warning2);

	CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription();

	bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model);
}
