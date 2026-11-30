using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Roulette
{
	public static class RouletteChipDescriptionBinarySerializer
	{
		public static void WriteRouletteChipDescription(this IBinaryWriteStream stream0, RouletteChipDescription value)
		{
		}

		public static bool TryReadRouletteChipDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out RouletteChipDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
