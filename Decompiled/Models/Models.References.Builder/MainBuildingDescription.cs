using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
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
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class MainBuildingDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public BoxColliderDescription[] BlockingColliders { get; }

	public Vector3 FurnitureSlotsInteractPosition { get; }

	public InteractDescription FurnitureInteractDescription { get; }

	public PlotConstructionSlotDescription CollectionTableSlot { get; }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> CargoWorkbenchSlots => null;

	public IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> StorageSlots => null;

	public IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> ShelvingSlots => null;

	public PlotLaptopDescription NpcSlot { get; }

	public Vector3 PlanningBoardPosition { get; }

	public PlotGarageDescription<PlotCarSlotDescription> CarGarage { get; }

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription> Doors => null;

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription> WindowBlinds => null;

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections => null;

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription> PlotContainers => null;

	public PlotMoneyWorkbenchDescription MoneyWorkbench { get; }

	public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers => null;

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription> WaterZones => null;

	public IReadOnlyList<TerrainCarveZoneDescription> TerrainCarveZones { get; }

	public PlotDefenseBlockDescription DefenseBlock { get; }

	public PlotBuildingDefenseSettingsDescription DefenseSettings => null;

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> FirstAidCabinetSlots => null;

	public PlotLaunderingCableDescription LaunderingCable { get; }

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> CargoWorkbenchSlotsCollection { get; }

	public Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> StorageSlotsCollection { get; }

	public Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> ShelvingSlotsCollection { get; }

	public Lazy<IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription>> DoorsCollection { get; }

	public Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> WindowBlindsCollection { get; }

	public Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> WindowBlindsAffectionsCollection { get; }

	public Lazy<IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription>> PlotContainersCollection { get; }

	public Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection { get; }

	public Lazy<IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> WaterZonesCollection { get; }

	public Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> FirstAidCabinetSlotsCollection { get; }

	public MainBuildingDescription(string id, int index, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> cargoWorkbenchSlotsCollection, Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> storageSlotsCollection, Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> shelvingSlotsCollection, PlotLaptopDescription npcSlot, Vector3 planningBoardPosition, PlotGarageDescription<PlotCarSlotDescription> carGarage, Lazy<IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> windowBlindsCollection, Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> windowBlindsAffectionsCollection, Lazy<IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription>> plotContainersCollection, PlotMoneyWorkbenchDescription moneyWorkbench, Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, Lazy<IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> waterZonesCollection, Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> firstAidCabinetSlotsCollection, PlotLaunderingCableDescription launderingCable)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
