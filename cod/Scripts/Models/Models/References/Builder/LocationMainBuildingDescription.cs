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

namespace Models.References.Builder
{
	public class LocationMainBuildingDescription : IEquatable<LocationMainBuildingDescription>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public Vector3 SlotsInteractPosition { get; set; }

		public InteractDescription FurnitureInteractDescription { get; set; }

		public OrientedPoint CollectionTablePoint { get; set; }

		[TupleElementNames(new string[] { "Point", "WorkbenchType" })]
		[field: TupleElementNames(new string[] { "Point", "WorkbenchType" })]
		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints
		{
			get; [param: TupleElementNames(new string[] { "Point", "WorkbenchType" })]
			set;
		}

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

		[TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
		[field: TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> FirstAidCabinetPoints
		{
			get; [param: TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
			set;
		}

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints { get; set; }

		public LocationPlotLaunderingCableDescription LocationPlotLaunderingCable { get; set; }

		public LocationMainBuildingDescription(Vector3 SlotsInteractPosition, InteractDescription FurnitureInteractDescription, OrientedPoint CollectionTablePoint, [TupleElementNames(new string[] { "Point", "WorkbenchType" })] IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints, IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers, IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, PlotLaptopDescription Npc, Vector3 PlanningBoard, LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription, IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds, IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections, LocationMoneyWorkbenchDescription MoneyWorkbenchDescription, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription, Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, [TupleElementNames(new string[] { "Point", "IsBuiltIn" })] IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> FirstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, LocationPlotLaunderingCableDescription LocationPlotLaunderingCable)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(LocationMainBuildingDescription left, LocationMainBuildingDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationMainBuildingDescription left, LocationMainBuildingDescription right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(LocationMainBuildingDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationMainBuildingDescription([System.Runtime.CompilerServices.Nullable(1)] LocationMainBuildingDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 SlotsInteractPosition, out InteractDescription FurnitureInteractDescription, out OrientedPoint CollectionTablePoint, [TupleElementNames(new string[] { "Point", "WorkbenchType" })] out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints, out IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, out IReadOnlyDictionary<PlotContainerDescription, LocationPlotContainerDescription> PlotContainers, out IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, out PlotLaptopDescription Npc, out Vector3 PlanningBoard, out LocationGarageDescription<PlotCarSlotDescription> CarGarageDescription, out IReadOnlyDictionary<MainBuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, LocationWindowBlindsDescription> WindowBlinds, out IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections, out LocationMoneyWorkbenchDescription MoneyWorkbenchDescription, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription, out Dictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, [TupleElementNames(new string[] { "Point", "IsBuiltIn" })] out IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> FirstAidCabinetPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, out LocationPlotLaunderingCableDescription LocationPlotLaunderingCable)
		{
			SlotsInteractPosition = default(Vector3);
			FurnitureInteractDescription = null;
			CollectionTablePoint = null;
			CargoWorkbenchPoints = null;
			StoragePoints = null;
			PlotContainers = null;
			ShelvingPoints = null;
			Npc = null;
			PlanningBoard = default(Vector3);
			CarGarageDescription = null;
			Doors = null;
			WindowBlinds = null;
			WindowBlindsAffections = null;
			MoneyWorkbenchDescription = null;
			Obbs = null;
			Aabb = default(AABB);
			DefenseBlockDescription = null;
			WaterZones = null;
			FirstAidCabinetPoints = null;
			FirstAidCabinetSpawnPoints = null;
			LocationPlotLaunderingCable = null;
		}
	}
}
