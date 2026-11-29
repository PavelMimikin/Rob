using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoWorkbench;
using Models.References.CryptoFarm;
using Models.References.DefenseBlock;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Interact;
using Models.References.Location;
using Models.References.Plot;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;

namespace Models.References.Builder;

public record LocationOutbuildingDescription(Vector3 SlotsInteractPosition, InteractDescription FurnitureInteractDescription, OrientedPoint CollectionTablePoint, LocationGarageDescription<PlotCarSlotDescription> CarGarage, LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage, IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> CargoWorkbenchPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> FirstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, (OrientedPoint Point, CargoChargeWorkbenchTypeDescription WorkbenchType)> CargoChargeWorkbenchPoints)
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

	public LocationGarageDescription<PlotCarSlotDescription> CarGarage { get; set; }

	public LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage { get; set; }

	public IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints { get; set; }

	public IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints { get; set; }

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors { get; set; }

	public IReadOnlyList<OBB> Obbs { get; set; }

	public AABB Aabb { get; set; }

	public LocationDefenseBlockDescription DefenseBlockDescription { get; set; }

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones { get; set; }

	public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> CargoWorkbenchPoints { get; set; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> FirstAidCabinetPoints { get; set; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints { get; set; }

	public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints { get; set; }

	public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints { get; set; }

	public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, (OrientedPoint Point, CargoChargeWorkbenchTypeDescription WorkbenchType)> CargoChargeWorkbenchPoints { get; set; }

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
	public virtual bool Equals(LocationOutbuildingDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationOutbuildingDescription(LocationOutbuildingDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Vector3 SlotsInteractPosition, out InteractDescription FurnitureInteractDescription, out OrientedPoint CollectionTablePoint, out LocationGarageDescription<PlotCarSlotDescription> CarGarage, out LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage, out IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, out IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, out IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription, out IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> CargoWorkbenchPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> FirstAidCabinetPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints, out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, (OrientedPoint Point, CargoChargeWorkbenchTypeDescription WorkbenchType)> CargoChargeWorkbenchPoints)
	{
		SlotsInteractPosition = default;
		FurnitureInteractDescription = null;
		CollectionTablePoint = null;
		CarGarage = null;
		HelicopterGarage = null;
		StoragePoints = null;
		ShelvingPoints = null;
		Doors = null;
		Obbs = null;
		Aabb = default;
		DefenseBlockDescription = null;
		WaterZones = null;
		CargoWorkbenchPoints = null;
		FirstAidCabinetPoints = null;
		FirstAidCabinetSpawnPoints = null;
		CryptoWorkbenchPoints = null;
		CargoProductionWorkbenchPoints = null;
		CargoChargeWorkbenchPoints = null;
	}
}
