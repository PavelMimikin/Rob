using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Settings
{
	[BinarySerializable]
	public class CarUpgradeConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxAdditionalTrunkCargoSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxAdditionalTrunkInventoryLines_003Ek__BackingField;

		public int MaxAdditionalTrunkCargoSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxAdditionalTrunkCargoSlots_003Ek__BackingField;
			}
		}

		public int MaxAdditionalTrunkInventoryLines
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxAdditionalTrunkInventoryLines_003Ek__BackingField;
			}
		}

		public CarUpgradeConfig(int maxAdditionalTrunkCargoSlots, int maxAdditionalTrunkInventoryLines)
		{
		}
	}
}
