using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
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
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class OutbuildingDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public BoxColliderDescription[] BlockingColliders { get; }

	public Vector3 FurnitureSlotsInteractPosition { get; }

	public InteractDescription FurnitureInteractDescription { get; }

	public PlotConstructionSlotDescription? CollectionTableSlot { get; }

	public bool HasCollectionTable => false;

	public PlotGarageDescription<PlotCarSlotDescription>? CarGarage { get; }

	public bool HasCarGarage => false;

	public PlotGarageDescription<PlotHelicopterSlotDescription>? HelicopterGarage { get; }

	public bool HasHelicopterGarage => false;

	public IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> StorageSlots => null;

	public IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> ShelvingSlots => null;

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription> Doors => null;

	public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers => null;

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription> WaterZones => null;

	public PlotDefenseBlockDescription DefenseBlock { get; }

	public PlotBuildingDefenseSettingsDescription DefenseSettings => null;

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> CargoWorkbenchSlots => null;

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> FirstAidCabinetSlots => null;

	public IReadOnlyList<PlotConstructionSlotDescription> CryptoWorkbenchSlots => null;

	public IReadOnlyList<PlotConstructionSlotDescription> CargoProductionWorkbenchSlots => null;

	public IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription> CargoChargeWorkbenchSlots => null;

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> StorageSlotsCollection { get; }

	public Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> ShelvingSlotsCollection { get; }

	public Lazy<IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription>> DoorsCollection { get; }

	public Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection { get; }

	public Lazy<IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> WaterZonesCollection { get; }

	public Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> CargoWorkbenchSlotsCollection { get; }

	public Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> FirstAidCabinetSlotsCollection { get; }

	public Lazy<IReadOnlyList<PlotConstructionSlotDescription>> CryptoWorkbenchSlotsCollection { get; }

	public Lazy<IReadOnlyList<PlotConstructionSlotDescription>> CargoProductionWorkbenchSlotsCollection { get; }

	public IReadOnlyList<TerrainCarveZoneDescription> TerrainCarveZones { get; }

	public Lazy<IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription>> CargoChargeWorkbenchSlotsCollection { get; }

	public OutbuildingDescription(string id, int index, IReadOnlyList<OBB> obbs, BoxColliderDescription[] blockingColliders, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription? collectionTableSlot, PlotGarageDescription<PlotCarSlotDescription>? carGarage, PlotGarageDescription<PlotHelicopterSlotDescription>? helicopterGarage, Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> storageSlotsCollection, Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> shelvingSlotsCollection, Lazy<IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, Lazy<IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> waterZonesCollection, Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> cargoWorkbenchSlotsCollection, Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> firstAidCabinetSlotsCollection, Lazy<IReadOnlyList<PlotConstructionSlotDescription>> cryptoWorkbenchSlotsCollection, Lazy<IReadOnlyList<PlotConstructionSlotDescription>> cargoProductionWorkbenchSlotsCollection, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, Lazy<IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription>> cargoChargeWorkbenchSlotsCollection)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
