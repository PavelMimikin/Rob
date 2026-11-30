using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.References.CargoExchangeWorkbench
{
	public static class CargoExchangeWorkbenchDescriptionBinarySerializer
	{
		public static void WriteCargoExchangeWorkbenchDescription(this IBinaryWriteStream stream0, CargoExchangeWorkbenchDescription value)
		{
		}

		public static bool TryReadCargoExchangeWorkbenchDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoExchangeWorkbenchDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
