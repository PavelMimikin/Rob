using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.MoneyWorkbench;
using Models.References.Plot;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;

namespace Models.References.Builder
{
	public static class MainBuildingDescriptionBinarySerializer
	{
		public static void WriteMainBuildingDescription(this IBinaryWriteStream stream0, MainBuildingDescription value)
		{
		}

		public static bool TryReadMainBuildingDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlotDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> MainBuildingPlotWaterZoneSlotDescriptionEnum, ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> MainBuildingWindowBlindsSlotDescriptionEnum, ReadOnlyEnum<MoneyWorkbenchDescription> MoneyWorkbenchDescriptionEnum, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> PlotBuildingCargoWorkbenchSlotDescriptionEnum, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingsDescriptionEnum, ReadOnlyEnum<PlotCarSlotDescription> PlotCarSlotDescriptionEnum, ReadOnlyEnum<PlotContainerContextDescription> PlotContainerContextDescriptionEnum, ReadOnlyEnum<PlotContainerDescription> PlotContainerDescriptionEnum, ReadOnlyEnum<ShelvingSlotDescription> ShelvingSlotDescriptionEnum, ReadOnlyEnum<StorageSlotDescription> StorageSlotDescriptionEnum, out MainBuildingDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> PlotBuildingCargoWorkbenchSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<StorageSlotDescription> StorageSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<ShelvingSlotDescription> ShelvingSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> MainBuildingWindowBlindsSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> MainBuildingWindowBlindsSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlotContainerContextDescription> PlotContainerContextDescriptionEnum, ReadOnlyEnum<PlotContainerDescription> PlotContainerDescriptionEnum, out Lazy<IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> MainBuildingPlotWaterZoneSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
