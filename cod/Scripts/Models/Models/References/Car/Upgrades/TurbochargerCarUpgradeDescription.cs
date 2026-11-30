using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class TurbochargerCarUpgradeDescription : CarUpgradeDescription
	{
		public TurbochargerCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
			: base(null, 0, null, null)
		{
		}
	}
}
