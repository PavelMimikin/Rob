using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;
using Models.References.Realm;

namespace Game.Battle.TraderInventory;

public class TraderSlotsModel : ReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IInventorySlotsModel, IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>
{
	private readonly Dictionary<InventorySlotDescription, BuyItemSlotModel> _traderModel;

	public List<(TierDescription tier, int startLine, int lineCount)> TierSlotPositions { get; }

	public IInventorySlotModel this[int index] => null;

	public TraderSlotsModel(ReferenceMapData<InventorySlotDescription, InventorySlotData> data, ReadOnlyEnum<InventorySlotDescription> descriptions)
		: base((ReadOnlyEnum<InventorySlotDescription>)null, (Func<InventorySlotDescription, IInventorySlotModel>)null)
	{
	}

	public void SetGroupPosition(TierDescription tier, int startLine, int lineCount)
	{
	}

	public void Set(IInventorySlotModel slot, InventoryItemDescription buyItemDescription, int buyItemIndex, TierDescription tier)
	{
	}

	public void Clear()
	{
	}

	public BuyItemSlotModel GetBuyItem(InventorySlotDescription index)
	{
		return null;
	}
}
