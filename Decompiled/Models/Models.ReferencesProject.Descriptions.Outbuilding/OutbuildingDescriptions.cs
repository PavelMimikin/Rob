using System;
using System.Collections.Generic;
using System.Numerics;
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

namespace Models.ReferencesProject.Descriptions.Outbuilding;

public static class OutbuildingDescriptions
{
	private static Enum<OutbuildingDescription> _enum;

	public static OutbuildingDescription CarGarage0 { get; }

	public static OutbuildingDescription CarGarage1 { get; }

	public static OutbuildingDescription CarLift { get; }

	public static OutbuildingDescription CryptoFarm1 { get; }

	public static ReadOnlyEnum<OutbuildingDescription> Enum => null;

	public static OutbuildingDescription HelicopterGarage0 { get; }

	public static OutbuildingDescription MethLab1 { get; }

	public static OutbuildingDescription NarcoFarm1 { get; }

	public static OutbuildingDescription Storage1 { get; }

	public static OutbuildingDescription Workshop1 { get; }

	private static OutbuildingDescription New(string id, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, PlotGarageDescription<PlotCarSlotDescription> carGarage, PlotGarageDescription<PlotHelicopterSlotDescription> helicopterGarage, IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> storageSlots, IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> shelvingSlots, IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerDescription> kinematicObjectsControllers, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription> waterZones, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> cargoWorkbenchSlots, IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> firstAidCabinetSlots, IReadOnlyList<PlotConstructionSlotDescription> cryptoWorkbenchSlots, IReadOnlyList<PlotConstructionSlotDescription> cargoProductionWorkbenchSlots, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription> cargoChargeWorkbenchSlots)
	{
		return null;
	}
}
