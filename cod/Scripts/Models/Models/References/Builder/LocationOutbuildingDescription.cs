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

namespace Models.References.Builder
{
	public class LocationOutbuildingDescription : IEquatable<LocationOutbuildingDescription>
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

		public LocationGarageDescription<PlotCarSlotDescription> CarGarage { get; set; }

		public LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage { get; set; }

		public IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints { get; set; }

		public IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints { get; set; }

		public IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public LocationDefenseBlockDescription DefenseBlockDescription { get; set; }

		public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones { get; set; }

		[TupleElementNames(new string[] { "Point", "WorkbenchType" })]
		[field: TupleElementNames(new string[] { "Point", "WorkbenchType" })]
		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints
		{
			get; [param: TupleElementNames(new string[] { "Point", "WorkbenchType" })]
			set;
		}

		[TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
		[field: TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> FirstAidCabinetPoints
		{
			get; [param: TupleElementNames(new string[] { "Point", "IsBuiltIn" })]
			set;
		}

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints { get; set; }

		public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints { get; set; }

		[TupleElementNames(new string[] { "Point", "WorkbenchType" })]
		[field: TupleElementNames(new string[] { "Point", "WorkbenchType" })]
		public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoChargeWorkbenchTypeDescription>> CargoChargeWorkbenchPoints
		{
			get; [param: TupleElementNames(new string[] { "Point", "WorkbenchType" })]
			set;
		}

		public LocationOutbuildingDescription(Vector3 SlotsInteractPosition, InteractDescription FurnitureInteractDescription, OrientedPoint CollectionTablePoint, LocationGarageDescription<PlotCarSlotDescription> CarGarage, LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage, IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, IReadOnlyList<OBB> Obbs, AABB Aabb, LocationDefenseBlockDescription DefenseBlockDescription, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, [TupleElementNames(new string[] { "Point", "WorkbenchType" })] IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints, [TupleElementNames(new string[] { "Point", "IsBuiltIn" })] IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> FirstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints, [TupleElementNames(new string[] { "Point", "WorkbenchType" })] IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoChargeWorkbenchTypeDescription>> CargoChargeWorkbenchPoints)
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
		public static bool operator !=(LocationOutbuildingDescription left, LocationOutbuildingDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationOutbuildingDescription left, LocationOutbuildingDescription right)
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
		public virtual bool Equals(LocationOutbuildingDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationOutbuildingDescription([System.Runtime.CompilerServices.Nullable(1)] LocationOutbuildingDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector3 SlotsInteractPosition, out InteractDescription FurnitureInteractDescription, out OrientedPoint CollectionTablePoint, out LocationGarageDescription<PlotCarSlotDescription> CarGarage, out LocationGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage, out IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> StoragePoints, out IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> ShelvingPoints, out IReadOnlyDictionary<OutbuildingDoorSlotDescription, LocationBuilderDoorDescription> Doors, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out LocationDefenseBlockDescription DefenseBlockDescription, out IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneEntityDescription> WaterZones, [TupleElementNames(new string[] { "Point", "WorkbenchType" })] out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoWorkbenchTypeDescription>> CargoWorkbenchPoints, [TupleElementNames(new string[] { "Point", "IsBuiltIn" })] out IReadOnlyDictionary<FirstAidCabinetSlotDescription, ValueTuple<OrientedPoint, bool>> FirstAidCabinetPoints, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, OrientedPoint> FirstAidCabinetSpawnPoints, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, OrientedPoint> CryptoWorkbenchPoints, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> CargoProductionWorkbenchPoints, [TupleElementNames(new string[] { "Point", "WorkbenchType" })] out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, ValueTuple<OrientedPoint, CargoChargeWorkbenchTypeDescription>> CargoChargeWorkbenchPoints)
		{
			SlotsInteractPosition = default(Vector3);
			FurnitureInteractDescription = null;
			CollectionTablePoint = null;
			CarGarage = null;
			HelicopterGarage = null;
			StoragePoints = null;
			ShelvingPoints = null;
			Doors = null;
			Obbs = null;
			Aabb = default(AABB);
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
}
