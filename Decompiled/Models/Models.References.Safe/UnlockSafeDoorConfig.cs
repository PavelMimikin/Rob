using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Safe;

[BinarySerializable]
public class UnlockSafeDoorConfig
{
	public int RequiredPlayersCount { get; }

	public long SetDrillTime { get; }

	public long RemoveDrillTime { get; }

	public int RemoveDrillCoinsReward { get; }

	public Func<InventoryItemDescription> DrillItemFunc { get; }

	public InventoryItemDescription DrillItem => null;

	public UnlockSafeDoorConfig(int requiredPlayersCount, long setDrillTime, long removeDrillTime, int removeDrillCoinsReward, Func<InventoryItemDescription> drillItemFunc)
	{
	}
}
