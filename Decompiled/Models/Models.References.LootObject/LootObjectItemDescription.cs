using System;
using Framework.Replication.EnumItem;
using Models.References.Achievement;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.References.LootObject.Generated;
using References.Attributes;

namespace Models.References.LootObject;

[BinarySerializable]
public class LootObjectItemDescription : EnumItem
{
	public Func<InventoryItemDescription> ItemDescriptionFunc { get; }

	public InventoryItemDescription ItemDescription => null;

	public int Count { get; }

	public int Ammo => 0;

	public int Durability { get; }

	public int TakeTime { get; }

	public Func<LootObjectCollidersDescription> LootObjectCollidersFunc { get; }

	public LootObjectCollidersDescription LootObjectColliders => null;

	public Func<InventoryItemDescription> CostItemDescriptionFunc { get; }

	public InventoryItemDescription CostItemDescription => null;

	public Func<GrandHeistDescription> GrandHeistDescriptionFunc { get; }

	public GrandHeistDescription GrandHeistDescription => null;

	public Func<AchievementDescription> StealingAchievementDescriptionFunc { get; }

	public AchievementDescription AchievementDescription => null;

	public LootObjectItemDescription(string id, int index, Func<InventoryItemDescription> itemDescriptionFunc, int count, int durability, int takeTime, Func<LootObjectCollidersDescription> lootObjectCollidersFunc, Func<InventoryItemDescription> costItemDescriptionFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc, Func<AchievementDescription> stealingAchievementDescriptionFunc)
		: base(null, 0)
	{
	}
}
