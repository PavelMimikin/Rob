using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References;
using Models.References.Builder;
using Models.References.CargoWorkbench;
using Models.References.Colliders;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;

namespace Models.ReferencesProject.Descriptions.MainBuilding
{
	public static class MainBuildingDescriptions
	{
		private static Enum<MainBuildingDescription> _enum;

		[CompilerGenerated]
		private static readonly MainBuildingDescription _003CHome0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MainBuildingDescription _003CHome1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MainBuildingDescription _003CHome2_003Ek__BackingField;

		public static ReadOnlyEnum<MainBuildingDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static MainBuildingDescription Home0
		{
			[CompilerGenerated]
			get
			{
				return _003CHome0_003Ek__BackingField;
			}
		}

		public static MainBuildingDescription Home1
		{
			[CompilerGenerated]
			get
			{
				return _003CHome1_003Ek__BackingField;
			}
		}

		public static MainBuildingDescription Home2
		{
			[CompilerGenerated]
			get
			{
				return _003CHome2_003Ek__BackingField;
			}
		}

		private static MainBuildingDescription New(string id, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> cargoWorkbenchSlots, IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> storageSlots, IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> shelvingSlots, PlotLaptopDescription npcSlot, Vector3 planningBoardPosition, PlotGarageDescription<PlotCarSlotDescription> carGarage, IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription> doors, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription> windowBlinds, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> windowBlindsAffections, IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription> plotContainers, PlotMoneyWorkbenchDescription moneyWorkbench, IReadOnlyList<KinematicObjectsControllerDescription> kinematicObjectsControllers, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription> waterZones, IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> firstAidCabinetSlots, PlotLaunderingCableDescription launderingCable)
		{
			return null;
		}
	}
}
