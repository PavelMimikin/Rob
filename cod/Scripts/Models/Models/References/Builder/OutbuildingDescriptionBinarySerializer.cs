using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;

namespace Models.References.Builder
{
	public static class OutbuildingDescriptionBinarySerializer
	{
		public static void WriteOutbuildingDescription(this IBinaryWriteStream stream0, OutbuildingDescription value)
		{
		}

		public static bool TryReadOutbuildingDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlotDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<OutbuildingDoorSlotDescription> OutbuildingDoorSlotDescriptionEnum, ReadOnlyEnum<OutbuildingPlotWaterZoneSlotDescription> OutbuildingPlotWaterZoneSlotDescriptionEnum, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> PlotBuildingCargoWorkbenchSlotDescriptionEnum, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingsDescriptionEnum, ReadOnlyEnum<PlotCarSlotDescription> PlotCarSlotDescriptionEnum, ReadOnlyEnum<PlotHelicopterSlotDescription> PlotHelicopterSlotDescriptionEnum, ReadOnlyEnum<ShelvingSlotDescription> ShelvingSlotDescriptionEnum, ReadOnlyEnum<StorageSlotDescription> StorageSlotDescriptionEnum, out OutbuildingDescription value0)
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

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<OutbuildingDoorSlotDescription> OutbuildingDoorSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<OutbuildingPlotWaterZoneSlotDescription> OutbuildingPlotWaterZoneSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> PlotBuildingCargoWorkbenchSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, out Lazy<IReadOnlyList<PlotConstructionSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, out Lazy<IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
