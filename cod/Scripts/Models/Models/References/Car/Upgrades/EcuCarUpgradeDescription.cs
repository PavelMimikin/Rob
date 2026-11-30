using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class EcuCarUpgradeDescription : CarUpgradeDescription
	{
		public EcuCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
			: base(null, 0, null, null)
		{
		}
	}
}
