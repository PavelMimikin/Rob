using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoWorkbench;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;

namespace Models.References.Builder;

public record MainBuildingEntityIds(int CollectionTableSlot, CollectionTableEntityIds CollectionTable, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> CargoWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds, IReadOnlyDictionary<StorageSlotDescription, int> StorageSlots, IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages, IReadOnlyDictionary<int, StorageSlotDescription> StorageSlotById, IReadOnlyDictionary<int, PlotContainerDescription> PlotContainerById, IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> PlotContainerIds, IReadOnlyDictionary<ShelvingSlotDescription, int> ShelvingSlots, IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings, int Npc, int PlanningBoard, GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds, IReadOnlyDictionary<MainBuildingDoorSlotDescription, int> DoorIds, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, int> WindowBlindsIds, MoneyWorkbenchEntityIds MoneyWorkbench, DefenseBlockEntityIds DefenseBlockEntityIds, IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, int> WaterZones, IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinetSlots, IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinets, int LaunderingCableEntityId, int FurnitureSlotEntityId)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public int CollectionTableSlot { get; set; }

	public CollectionTableEntityIds CollectionTable { get; set; }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> CargoWorkbenchSlots { get; set; }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds { get; set; }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds { get; set; }

	public IReadOnlyDictionary<StorageSlotDescription, int> StorageSlots { get; set; }

	public IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages { get; set; }

	public IReadOnlyDictionary<int, StorageSlotDescription> StorageSlotById { get; set; }

	public IReadOnlyDictionary<int, PlotContainerDescription> PlotContainerById { get; set; }

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> PlotContainerIds { get; set; }

	public IReadOnlyDictionary<ShelvingSlotDescription, int> ShelvingSlots { get; set; }

	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings { get; set; }

	public int Npc { get; set; }

	public int PlanningBoard { get; set; }

	public GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds { get; set; }

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, int> DoorIds { get; set; }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, int> WindowBlindsIds { get; set; }

	public MoneyWorkbenchEntityIds MoneyWorkbench { get; set; }

	public DefenseBlockEntityIds DefenseBlockEntityIds { get; set; }

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, int> WaterZones { get; set; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinetSlots { get; set; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinets { get; set; }

	public int LaunderingCableEntityId { get; set; }

	public int FurnitureSlotEntityId { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(MainBuildingEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected MainBuildingEntityIds(MainBuildingEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int CollectionTableSlot, out CollectionTableEntityIds CollectionTable, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> CargoWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds, out IReadOnlyDictionary<StorageSlotDescription, int> StorageSlots, out IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages, out IReadOnlyDictionary<int, StorageSlotDescription> StorageSlotById, out IReadOnlyDictionary<int, PlotContainerDescription> PlotContainerById, out IReadOnlyDictionary<PlotContainerDescription, PlotContainerEntityIds> PlotContainerIds, out IReadOnlyDictionary<ShelvingSlotDescription, int> ShelvingSlots, out IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings, out int Npc, out int PlanningBoard, out GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds, out IReadOnlyDictionary<MainBuildingDoorSlotDescription, int> DoorIds, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, int> WindowBlindsIds, out MoneyWorkbenchEntityIds MoneyWorkbench, out DefenseBlockEntityIds DefenseBlockEntityIds, out IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, int> WaterZones, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinetSlots, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinets, out int LaunderingCableEntityId, out int FurnitureSlotEntityId)
	{
		CollectionTableSlot = default;
		CollectionTable = null;
		CargoWorkbenchSlots = null;
		CargoOpenWorkbenchEntityIds = null;
		CargoExchangeWorkbenchEntityIds = null;
		StorageSlots = null;
		Storages = null;
		StorageSlotById = null;
		PlotContainerById = null;
		PlotContainerIds = null;
		ShelvingSlots = null;
		Shelvings = null;
		Npc = default;
		PlanningBoard = default;
		CarGarageEntityIds = null;
		DoorIds = null;
		WindowBlindsIds = null;
		MoneyWorkbench = null;
		DefenseBlockEntityIds = null;
		WaterZones = null;
		FirstAidCabinetSlots = null;
		FirstAidCabinets = null;
		LaunderingCableEntityId = default;
		FurnitureSlotEntityId = default;
	}
}
