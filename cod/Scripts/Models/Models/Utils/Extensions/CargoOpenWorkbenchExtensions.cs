using System;
using System.Numerics;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models;
using Models.Models.CargoOpenWorkbench;
using Models.Models.EntityIdGenerator;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Models.References.Cargo;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Collection;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CargoOpenWorkbenchExtensions
	{
		private static Vector3 GetInteractPoint(Vector3 position, Quaternion orientation, Vector3 localCenterPoint)
		{
			return default(Vector3);
		}

		public static CargoOpenWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		private static CargoOpenWorkbenchUpgradeSlotsEntityIds BuildUpgradesEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationCargoOpenWorkbenchDescription BuildLocationDescription(CargoOpenWorkbenchDescription description, OrientedPoint orientedPoint, CargoOpenWorkbenchEntityIds entityIds)
		{
			return null;
		}

		public static CargoOpenWorkbenchModel BuildModel(CargoOpenWorkbenchData data, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDescription cargoOpenWorkbenchDescription, CargoOpenWorkbenchEntityIds cargoOpenWorkbenchEntityIds, OrientedPoint orientedPoint)
		{
			return null;
		}

		public static CargoOpenWorkbenchSlotDescription GetCargoSlotByUpgradeSlot(CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription slot)
		{
			return null;
		}

		public static CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription GetUpgradeSlotByCargoSlot(CargoOpenWorkbenchSlotDescription slot)
		{
			return null;
		}

		public static bool HasLootInside(CargoOpenWorkbenchModel cargoOpenWorkbenchModel)
		{
			return false;
		}

		public static int GetAssetsValue(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, WorldEntitiesModel worldEntitiesModel)
		{
			return 0;
		}

		public static int GetSlotsAssetsValue(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, WorldEntitiesModel worldEntitiesModel)
		{
			return 0;
		}

		public static ReadOnlyEnum<CargoOpenWorkbenchSlotDescription> BuildCargoOpenWorkbenchSlotsEnum(ReadOnlyEnum<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptions)
		{
			return null;
		}

		public static ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> BuildSlotsEnum<T>(ReadOnlyEnum<T> buildingDescriptions, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> plotBuildingCargoWorkbenchSlots, Func<T, int> getBuildingSlotsCount) where T : class, IEnumItem
		{
			return null;
		}

		public static bool CanBeOpened(this CargoDescription cargoDescription, CargoOpenWorkbenchDescription workbenchDescription)
		{
			return false;
		}

		public static bool CheckSpawnLootOnSwap(CargoOpenWorkbenchModel model, CargoOpenWorkbenchDescription newDescription, long now)
		{
			return false;
		}

		public static bool IsCollectionCargo(CargoDescription cargo, out CollectionDescription collectionDescription)
		{
			collectionDescription = null;
			return false;
		}

		public static bool IsCollectionCargo(ComputedReferences computedReferences, CargoDescription cargo, out CollectionDescription collectionDescription)
		{
			collectionDescription = null;
			return false;
		}
	}
}
