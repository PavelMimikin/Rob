using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.Models.EntityIdGenerator;
using Models.References.Builder;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CargoProductionWorkbenchExtensions
	{
		public static CargoProductionWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		private static CargoProductionWorkbenchUpgradesEntityIds BuildUpgradesEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static ReadOnlyEnum<CargoProductionWorkbenchSlotDescription> BuildCargoProductionWorkbenchOutbuildingSlotsEnum(ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions)
		{
			return null;
		}

		public static ReadOnlyEnum<CargoProductionWorkbenchResultCargoSlotDescription> BuildCargoProductionWorkbenchResultCargoSlotsEnum(ReadOnlyEnum<CargoProductionWorkbenchDescription> workbenchDescriptions)
		{
			return null;
		}

		public static CargoProductionWorkbenchModel BuildModel(CargoProductionWorkbenchData data, CargoProductionWorkbenchSlotDescription slot, CargoProductionWorkbenchEntityIds entityIds, OrientedPoint orientedPoint)
		{
			return null;
		}

		private static LocationCargoProductionWorkbenchDescription BuildLocationDescription(CargoProductionWorkbenchDescription description, OrientedPoint orientedPoint, CargoProductionWorkbenchEntityIds entityIds)
		{
			return null;
		}

		public static int GetAssetsValue(CargoProductionWorkbenchModel model)
		{
			return 0;
		}

		public static bool IsWorking(long endTs)
		{
			return false;
		}

		public static bool IsWorking(CargoProductionWorkbenchModel model)
		{
			return false;
		}

		public static bool IsEmpty(CargoProductionWorkbenchRecipeDescription recipe, IEnumerable<CargoProductionWorkbenchResultCargoSlotModel> slots)
		{
			return false;
		}

		public static bool IsEmpty(CargoProductionWorkbenchModel model)
		{
			return false;
		}

		public static bool IsResultCargoSlotsEmpty(IEnumerable<CargoProductionWorkbenchResultCargoSlotModel> slots)
		{
			return false;
		}

		public static bool IsResultCargoSlotEmpty(CargoProductionWorkbenchResultCargoSlotModel model)
		{
			return false;
		}

		public static bool TryGetEmptyResultCargoSlot(CargoProductionWorkbenchModel model, out CargoProductionWorkbenchResultCargoSlotModel result)
		{
			result = null;
			return false;
		}

		public static bool CheckSpawnOrLostLootOnSwap(CargoProductionWorkbenchModel model, CargoProductionWorkbenchDescription newDescription)
		{
			return false;
		}
	}
}
