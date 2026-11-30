using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class SteeringRackCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteSteeringRackCarUpgradeDescription(this IBinaryWriteStream stream0, SteeringRackCarUpgradeDescription value)
		{
		}

		public static bool TryReadSteeringRackCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out SteeringRackCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
