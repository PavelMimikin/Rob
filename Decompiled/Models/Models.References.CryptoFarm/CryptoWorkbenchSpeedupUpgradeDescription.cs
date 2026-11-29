using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	public float SpeedupModifier { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public CryptoWorkbenchSpeedupUpgradeDescription(string id, int index, float speedupModifier, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}
}
