using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Inventory;

namespace Models.References.Cop
{
	public static class CopPresetDescriptionBinarySerializer
	{
		public static void WriteCopPresetDescription(this IBinaryWriteStream stream0, CopPresetDescription value)
		{
		}

		public static bool TryReadCopPresetDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CopCustomizeDescription> CopCustomizeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum, ReadOnlyEnum<PoliceBadgeDescription> PoliceBadgeDescriptionEnum, out CopPresetDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
