using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchDescription : MyEnumItem
{
	public Func<CargoChargeWorkbenchTypeDescription> WorkbenchTypeFunc { get; }

	public CargoChargeWorkbenchTypeDescription WorkbenchType => null;

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItemDescription => null;

	public int CargoInventorySlotsCount { get; }

	public long TickPeriod { get; }

	public bool CanCollectChargedCargoReward { get; }

	public long CollectChargedCargoRewardTime { get; }

	public CollidersDescription Colliders { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 SpawnLootPoint { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public Lazy<IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> AvailableSpeedupUpgradeSlotsLazy { get; }

	public IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> AvailableSpeedupUpgradeSlots => null;

	public CargoChargeWorkbenchDescription(string id, int index, Func<CargoChargeWorkbenchTypeDescription> workbenchTypeFunc, Func<InventoryItemDescription> inventoryItemFunc, int cargoInventorySlotsCount, long tickPeriod, bool canCollectChargedCargoReward, long collectChargedCargoRewardTime, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, Lazy<IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> availableSpeedupUpgradeSlotsLazy)
		: base(null, 0)
	{
	}
}
