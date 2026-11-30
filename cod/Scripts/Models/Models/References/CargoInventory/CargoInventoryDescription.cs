using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using References.Attributes;

namespace Models.References.CargoInventory
{
	[BinarySerializable]
	public class CargoInventoryDescription
	{
		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoInventorySlotDescription> _003CSlots_003Ek__BackingField;

		public ReadOnlyEnum<CargoInventorySlotDescription> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public CargoInventoryDescription(ReadOnlyEnum<CargoInventorySlotDescription> slots)
		{
		}
	}
}
