using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Cargo
{
	public static class ChargedCargoCollectRewardDescriptionBinarySerializer
	{
		public static void WriteChargedCargoCollectRewardDescription(this IBinaryWriteStream stream0, ChargedCargoCollectRewardDescription value)
		{
		}

		public static bool TryReadChargedCargoCollectRewardDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out ChargedCargoCollectRewardDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
