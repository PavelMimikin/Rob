using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchEfficiencyUpgradeDescription : MyEnumItem
{
	public float ResourceDecreaseModifier { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public CryptoWorkbenchEfficiencyUpgradeDescription(string id, int index, float resourceDecreaseModifier, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}
}
