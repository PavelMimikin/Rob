using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoWorkbench;
using Models.References.CryptoFarm;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water.Plot;

namespace Models.References.Builder
{
	public class OutbuildingEntityIds : IEquatable<OutbuildingEntityIds>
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

		public int CollectionTableSlot { get; set; }

		public CollectionTableEntityIds CollectionTableEntityIds { get; set; }

		public GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds { get; set; }

		public GarageEntityIds<PlotHelicopterSlotDescription> HelicopterGarageEntityIds { get; set; }

		public IReadOnlyDictionary<StorageSlotDescription, int> StorageSlots { get; set; }

		public IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages { get; set; }

		public IReadOnlyDictionary<int, StorageSlotDescription> StorageSlotById { get; set; }

		public IReadOnlyDictionary<ShelvingSlotDescription, int> ShelvingSlots { get; set; }

		public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings { get; set; }

		public IReadOnlyDictionary<OutbuildingDoorSlotDescription, int> DoorIds { get; set; }

		public DefenseBlockEntityIds DefenseBlockEntityIds { get; set; }

		public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, int> WaterZones { get; set; }

		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> CargoWorkbenchSlots { get; set; }

		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds { get; set; }

		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds { get; set; }

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinetSlots { get; set; }

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinets { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, int> CryptoWorkbenchSlots { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> CryptoWorkbenchEntityIds { get; set; }

		public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, int> CargoProductionWorkbenchSlots { get; set; }

		public IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> CargoProductionWorkbenchEntityIds { get; set; }

		public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, int> CargoChargeWorkbenchSlots { get; set; }

		public IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> CargoChargeWorkbenchEntityIds { get; set; }

		public int FurnitureSlotEntityId { get; set; }

		public OutbuildingEntityIds(int CollectionTableSlot, CollectionTableEntityIds CollectionTableEntityIds, GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds, GarageEntityIds<PlotHelicopterSlotDescription> HelicopterGarageEntityIds, IReadOnlyDictionary<StorageSlotDescription, int> StorageSlots, IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages, IReadOnlyDictionary<int, StorageSlotDescription> StorageSlotById, IReadOnlyDictionary<ShelvingSlotDescription, int> ShelvingSlots, IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings, IReadOnlyDictionary<OutbuildingDoorSlotDescription, int> DoorIds, DefenseBlockEntityIds DefenseBlockEntityIds, IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, int> WaterZones, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> CargoWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds, IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinetSlots, IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinets, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, int> CryptoWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> CryptoWorkbenchEntityIds, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, int> CargoProductionWorkbenchSlots, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> CargoProductionWorkbenchEntityIds, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, int> CargoChargeWorkbenchSlots, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> CargoChargeWorkbenchEntityIds, int FurnitureSlotEntityId)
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
		public static bool operator !=(OutbuildingEntityIds left, OutbuildingEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(OutbuildingEntityIds left, OutbuildingEntityIds right)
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
		public virtual bool Equals(OutbuildingEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingEntityIds([System.Runtime.CompilerServices.Nullable(1)] OutbuildingEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int CollectionTableSlot, out CollectionTableEntityIds CollectionTableEntityIds, out GarageEntityIds<PlotCarSlotDescription> CarGarageEntityIds, out GarageEntityIds<PlotHelicopterSlotDescription> HelicopterGarageEntityIds, out IReadOnlyDictionary<StorageSlotDescription, int> StorageSlots, out IReadOnlyDictionary<StorageSlotDescription, StorageEntityIds> Storages, out IReadOnlyDictionary<int, StorageSlotDescription> StorageSlotById, out IReadOnlyDictionary<ShelvingSlotDescription, int> ShelvingSlots, out IReadOnlyDictionary<ShelvingSlotDescription, ShelvingEntityIds> Shelvings, out IReadOnlyDictionary<OutbuildingDoorSlotDescription, int> DoorIds, out DefenseBlockEntityIds DefenseBlockEntityIds, out IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, int> WaterZones, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> CargoWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchEntityIds> CargoOpenWorkbenchEntityIds, out IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchEntityIds> CargoExchangeWorkbenchEntityIds, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinetSlots, out IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> FirstAidCabinets, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, int> CryptoWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchEntityIds> CryptoWorkbenchEntityIds, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, int> CargoProductionWorkbenchSlots, out IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchEntityIds> CargoProductionWorkbenchEntityIds, out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, int> CargoChargeWorkbenchSlots, out IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds> CargoChargeWorkbenchEntityIds, out int FurnitureSlotEntityId)
		{
			CollectionTableSlot = default(int);
			CollectionTableEntityIds = null;
			CarGarageEntityIds = null;
			HelicopterGarageEntityIds = null;
			StorageSlots = null;
			Storages = null;
			StorageSlotById = null;
			ShelvingSlots = null;
			Shelvings = null;
			DoorIds = null;
			DefenseBlockEntityIds = null;
			WaterZones = null;
			CargoWorkbenchSlots = null;
			CargoOpenWorkbenchEntityIds = null;
			CargoExchangeWorkbenchEntityIds = null;
			FirstAidCabinetSlots = null;
			FirstAidCabinets = null;
			CryptoWorkbenchSlots = null;
			CryptoWorkbenchEntityIds = null;
			CargoProductionWorkbenchSlots = null;
			CargoProductionWorkbenchEntityIds = null;
			CargoChargeWorkbenchSlots = null;
			CargoChargeWorkbenchEntityIds = null;
			FurnitureSlotEntityId = default(int);
		}
	}
}
