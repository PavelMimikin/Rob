using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class TrunkCargoInventoryCarUpgradeDescription : CarUpgradeDescription
	{
		[CompilerGenerated]
		private readonly int _003CAdditionalSlots_003Ek__BackingField;

		public int AdditionalSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlots_003Ek__BackingField;
			}
		}

		public TrunkCargoInventoryCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, int additionalSlots)
			: base(null, 0, null, null)
		{
		}
	}
}
