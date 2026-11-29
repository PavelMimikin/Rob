using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Settlement;

[BinarySerializable]
public class EvictConfig
{
	public Func<InventoryItemDescription> PriceItemFunc { get; }

	public InventoryItemDescription PriceItem => null;

	public long CastTime { get; }

	public EvictConfig(Func<InventoryItemDescription> priceItemFunc, long castTime)
	{
	}
}
