using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.DefenseBlock;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Interact;
using Models.References.Location;
using Models.References.MoneyWorkbench;
using Models.References.Plot;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;

namespace Models.References.Builder;

public record LocationMainBuildingDescription(Vector3 SlotsInteractPosition, InteractDescription FurnitureInteractDescription, OrientedPoint CollectionTablePoint, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> CargoWorkbenchPoints, IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers, IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, PlotLaptopDescription Npc, Vector3 PlanningBoard, LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription, IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections, LocationMoneyWorkbenchDescription MoneyWorkbenchDescription, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription, Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> FirstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, LocationPlotLaunderingCableDescription LocationPlotLaunderingCable)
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

	public Vector3 SlotsInteractPosition { get; set; }

	public InteractDescription FurnitureInteractDescription { get; set; }

	public OrientedPoint CollectionTablePoint { get; set; }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> CargoWorkbenchPoints { get; set; }

	public IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints { get; set; }

	public IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers { get; set; }

	public IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints { get; set; }

	public PlotLaptopDescription Npc { get; set; }

	public Vector3 PlanningBoard { get; set; }

	public LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription { get; set; }

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors { get; set; }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds { get; set; }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections { get; set; }

	public LocationMoneyWorkbenchDescription MoneyWorkbenchDescription { get; set; }

	public IReadOnlyList<OBB> Obbs { get; set; }

	public AABB Aabb { get; set; }

	public LocationDefenseBlockDescription DefenseBlockDescription { get; set; }

	public Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones { get; set; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> FirstAidCabinetPoints { get; set; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints { get; set; }

	public LocationPlotLaunderingCableDescription LocationPlotLaunderingCable { get; set; }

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
	public virtual bool Equals(LocationMainBuildingDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationMainBuildingDescription(LocationMainBuildingDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 SlotsInteractPosition, out InteractDescription FurnitureInteractDescription, out OrientedPoint CollectionTablePoint, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> CargoWorkbenchPoints, out IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, out IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers, out IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, out PlotLaptopDescription Npc, out Vector3 PlanningBoard, out LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription, out IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections, out LocationMoneyWorkbenchDescription MoneyWorkbenchDescription, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription, out Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> FirstAidCabinetPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, out LocationPlotLaunderingCableDescription LocationPlotLaunderingCable)
	{
		SlotsInteractPosition = default;
		FurnitureInteractDescription = null;
		CollectionTablePoint = null;
		CargoWorkbenchPoints = null;
		StoragePoints = null;
		PlotContainers = null;
		ShelvingPoints = null;
		Npc = null;
		PlanningBoard = default;
		CarGarageDescription = null;
		Doors = null;
		WindowBlinds = null;
		WindowBlindsAffections = null;
		MoneyWorkbenchDescription = null;
		Obbs = null;
		Aabb = default;
		DefenseBlockDescription = null;
		WaterZones = null;
		FirstAidCabinetPoints = null;
		FirstAidCabinetSpawnPoints = null;
		LocationPlotLaunderingCable = null;
	}
}
