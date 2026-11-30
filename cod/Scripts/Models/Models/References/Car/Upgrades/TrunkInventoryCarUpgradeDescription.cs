using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class TrunkInventoryCarUpgradeDescription : CarUpgradeDescription
	{
		[CompilerGenerated]
		private readonly int _003CAdditionalLines_003Ek__BackingField;

		public int AdditionalLines
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalLines_003Ek__BackingField;
			}
		}

		public TrunkInventoryCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, int additionalLines)
			: base(null, 0, null, null)
		{
		}
	}
}
