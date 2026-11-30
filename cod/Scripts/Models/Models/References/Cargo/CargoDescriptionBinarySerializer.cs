using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Models.References.Cargo
{
	public static class CargoDescriptionBinarySerializer
	{
		public static void WriteCargoDescription(this IBinaryWriteStream stream0, CargoDescription value)
		{
		}

		public static bool TryReadCargoDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewardDescriptionEnum, ReadOnlyEnum<CumulativeCargoDescription> CumulativeCargoDescriptionEnum, out CargoDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
