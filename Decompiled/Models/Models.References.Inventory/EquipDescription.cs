using System;
using System.Collections.Generic;

namespace Models.References.Inventory;

public class EquipDescription
{
	public static readonly List<EquipDescription> Items;

	public Func<WeaponPreset> PrimaryWeaponFunc { get; }

	public WeaponPreset PrimaryWeapon => null;

	public Func<WeaponPreset> SecondaryWeaponFunc { get; }

	public WeaponPreset SecondaryWeapon => null;

	public EquipPresetDescription EquipPreset { get; }

	public static EquipDescription DevelopStart { get; }

	public static EquipDescription DevelopRespawn { get; }

	public static EquipDescription PlaytestStart { get; }

	public static EquipDescription PlaytestRespawn { get; }

	public static EquipDescription ProductionStart { get; }

	public static EquipDescription ProductionRespawn { get; }

	public static EquipDescription PerformanceStart { get; }

	public static EquipDescription PerformanceRespawn { get; }

	private EquipDescription(Func<WeaponPreset> primaryWeaponFunc, Func<WeaponPreset> secondaryWeaponFunc, EquipPresetDescription equipPreset)
	{
	}
}
