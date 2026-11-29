using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchConfig
{
	public int OutputItemStackSize => 0;

	public Func<InventoryItemDescription> OutputItemFunc { get; }

	public InventoryItemDescription OutputItem => null;

	public Func<InventoryItemDescription> BrokenCardFunc { get; }

	public InventoryItemDescription BrokenCard => null;

	public CryptoWorkbenchConfig(Func<InventoryItemDescription> outputItemFunc, Func<InventoryItemDescription> brokenCardFunc)
	{
	}
}
