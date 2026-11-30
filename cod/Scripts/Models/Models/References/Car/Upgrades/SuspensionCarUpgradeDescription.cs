using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class SuspensionCarUpgradeDescription : CarUpgradeDescription
	{
		public SuspensionCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
			: base(null, 0, null, null)
		{
		}
	}
}
