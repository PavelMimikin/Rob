using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassFreeRewardDescription
{
	public int Price { get; }

	public InventoryItemWithAmount? Item { get; }

	public Func<BattlePassRandomItemDescription> RandomItemFunc { get; }

	public BattlePassRandomItemDescription RandomItem => null;

	public bool IsRandom => false;

	public BattlePassFreeRewardDescription(int price, InventoryItemWithAmount? item, Func<BattlePassRandomItemDescription> randomItemFunc)
	{
	}

	private static BattlePassFreeRewardDescription New(int price, InventoryItemWithAmount? item, BattlePassRandomItemDescription randomItem)
	{
		return null;
	}

	public static BattlePassFreeRewardDescription Static(int price, InventoryItemDescription item, int amount)
	{
		return null;
	}

	public static BattlePassFreeRewardDescription Random(int price, BattlePassRandomItemDescription randomItem)
	{
		return null;
	}
}
