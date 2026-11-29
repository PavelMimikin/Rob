using System.Collections.Generic;
using Models.References.Inventory;

namespace Models.Models.BattleCharacterLootNotification;

public class BattleCharacterLootNotificationModel
{
	private readonly List<(InventoryItemDescription Item, int Amount, bool IsLost)> _items;

	public IReadOnlyCollection<(InventoryItemDescription Item, int Amount, bool IsLost)> Items => null;

	public void LootReceived(InventoryItemDescription item, int amount)
	{
	}

	public void LootLost(InventoryItemDescription item, int amount)
	{
	}

	private void Add(InventoryItemDescription item, int amount, bool isLost)
	{
	}

	public void Clear()
	{
	}
}
