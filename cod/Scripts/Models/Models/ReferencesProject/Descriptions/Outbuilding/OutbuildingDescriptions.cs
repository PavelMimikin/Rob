using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References;
using Models.References.Builder;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Colliders;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;

namespace Models.ReferencesProject.Descriptions.Outbuilding
{
	public static class OutbuildingDescriptions
	{
		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CCarGarage0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CCarGarage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CCarLift_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CCryptoFarm1_003Ek__BackingField;

		private static Enum<OutbuildingDescription> _enum;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CHelicopterGarage0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CMethLab1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CNarcoFarm1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CStorage1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDescription _003CWorkshop1_003Ek__BackingField;

		public static OutbuildingDescription CarGarage0
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage0_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription CarGarage1
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage1_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription CarLift
		{
			[CompilerGenerated]
			get
			{
				return _003CCarLift_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription CryptoFarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoFarm1_003Ek__BackingField;
			}
		}

		public static ReadOnlyEnum<OutbuildingDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static OutbuildingDescription HelicopterGarage0
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterGarage0_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription MethLab1
		{
			[CompilerGenerated]
			get
			{
				return _003CMethLab1_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription NarcoFarm1
		{
			[CompilerGenerated]
			get
			{
				return _003CNarcoFarm1_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription Storage1
		{
			[CompilerGenerated]
			get
			{
				return _003CStorage1_003Ek__BackingField;
			}
		}

		public static OutbuildingDescription Workshop1
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkshop1_003Ek__BackingField;
			}
		}

		private static OutbuildingDescription New(string id, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, PlotGarageDescription<PlotCarSlotDescription> carGarage, PlotGarageDescription<PlotHelicopterSlotDescription> helicopterGarage, IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> storageSlots, IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> shelvingSlots, IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerDescription> kinematicObjectsControllers, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription> waterZones, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> cargoWorkbenchSlots, IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> firstAidCabinetSlots, IReadOnlyList<PlotConstructionSlotDescription> cryptoWorkbenchSlots, IReadOnlyList<PlotConstructionSlotDescription> cargoProductionWorkbenchSlots, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription> cargoChargeWorkbenchSlots)
		{
			return null;
		}
	}
}
