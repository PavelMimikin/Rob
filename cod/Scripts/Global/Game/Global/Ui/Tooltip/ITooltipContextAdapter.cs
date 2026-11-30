using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.Tooltip
{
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

		[TupleElementNames(new string[] { "current", "max" })]
		ValueTuple<int, int> CumulativeProgress { get; }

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

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		IReadOnlyList<ValueTuple<string, string, bool>> ItemStatsStrings { get; }

		bool TryGetRequiredAuthorityLevel(out int level);

		bool TryGetWarnings([CanBeNull] out IText warning1, [CanBeNull] out IText warning2);

		CarUpgradesHolderTypeDescription GetCarUpgradesHolderTypeDescription();

		bool TryGetCarUpgradeStatsModel(out CarUpgradeViewStatsModel model);
	}
}
