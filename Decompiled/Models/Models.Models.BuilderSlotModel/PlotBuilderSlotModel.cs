using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Identified;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.CargoWorkbenches;
using Models.Models.CryptoWorkbenchModel;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Builder;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Collection;
using Models.References.CryptoFarm;
using Models.References.FirstAidCabinet;
using Models.References.MoneyWorkbench;
using Models.References.Shelving;
using Models.References.Storage;

namespace Models.Models.BuilderSlotModel;

public abstract record PlotBuilderSlotModel(PlotBuilderSlotTypeDescription SlotType, IIdentified SlotId, Vector3 Position)
{
	public record MainBuilding(IPrimitiveModel<MainBuildingDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IPrimitiveModel<MainBuildingDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuilding? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuilding(MainBuilding original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPrimitiveModel<MainBuildingDescription> SlotModel, out Vector3 Position)
		{
			SlotModel = null;
			Position = default;
		}
	}

	public record CompoundWall(IPrimitiveModel<CompoundWallDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IPrimitiveModel<CompoundWallDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CompoundWall? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CompoundWall(CompoundWall original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPrimitiveModel<CompoundWallDescription> SlotModel, out Vector3 Position)
		{
			SlotModel = null;
			Position = default;
		}
	}

	public record Outbuilding(OutbuildingSlotDescription SlotDescription, IPrimitiveModel<OutbuildingDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription SlotDescription { get; set; }

		public IPrimitiveModel<OutbuildingDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Outbuilding? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Outbuilding(Outbuilding original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription SlotDescription, out IPrimitiveModel<OutbuildingDescription> SlotModel, out Vector3 Position)
		{
			SlotDescription = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record CollectionTable(IPrimitiveModel<CollectionTableDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IPrimitiveModel<CollectionTableDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CollectionTable? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CollectionTable(CollectionTable original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPrimitiveModel<CollectionTableDescription> SlotModel, out Vector3 Position)
		{
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingCollectionTable(OutbuildingSlotDescription OutbuildingSlot, IPrimitiveModel<CollectionTableDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public IPrimitiveModel<CollectionTableDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCollectionTable? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCollectionTable(OutbuildingCollectionTable original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out IPrimitiveModel<CollectionTableDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingCargoWorkbench(PlotBuildingCargoWorkbenchSlotDescription Slot, CargoWorkbenchTypeDescription WorkbenchSlotType, CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel, PlotSlotDescription PlotSlotDescription, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public CargoWorkbenchTypeDescription WorkbenchSlotType { get; set; }

		public CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel { get; set; }

		public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel { get; set; }

		public PlotSlotDescription PlotSlotDescription { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingCargoWorkbench? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingCargoWorkbench(MainBuildingCargoWorkbench original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoWorkbenchTypeDescription WorkbenchSlotType, out CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel, out CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel, out PlotSlotDescription PlotSlotDescription, out Vector3 Position)
		{
			Slot = null;
			WorkbenchSlotType = null;
			CargoOpenWorkbenchesModel = null;
			CargoExchangeWorkbenchesModel = null;
			PlotSlotDescription = null;
			Position = default;
		}
	}

	public record MainBuildingStorage(StorageSlotDescription Slot, IPrimitiveModel<StorageDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public StorageSlotDescription Slot { get; set; }

		public IPrimitiveModel<StorageDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingStorage? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingStorage(MainBuildingStorage original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out StorageSlotDescription Slot, out IPrimitiveModel<StorageDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingShelving(ShelvingSlotDescription Slot, IPrimitiveModel<ShelvingDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public ShelvingSlotDescription Slot { get; set; }

		public IPrimitiveModel<ShelvingDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingShelving? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingShelving(MainBuildingShelving original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ShelvingSlotDescription Slot, out IPrimitiveModel<ShelvingDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingStorage(OutbuildingSlotDescription OutbuildingSlot, StorageSlotDescription Slot, IPrimitiveModel<StorageDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public StorageSlotDescription Slot { get; set; }

		public IPrimitiveModel<StorageDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingStorage? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingStorage(OutbuildingStorage original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out StorageSlotDescription Slot, out IPrimitiveModel<StorageDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingShelving(OutbuildingSlotDescription OutbuildingSlot, ShelvingSlotDescription Slot, IPrimitiveModel<ShelvingDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public ShelvingSlotDescription Slot { get; set; }

		public IPrimitiveModel<ShelvingDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingShelving? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingShelving(OutbuildingShelving original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out ShelvingSlotDescription Slot, out IPrimitiveModel<ShelvingDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot(PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel { get; set; }

		public CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade { get; set; }

		public IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot(MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, out CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, out IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			CargoOpenWorkbenchSlotModel = null;
			CompatibleUpgrade = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingCargoOpenWorkbenchUpgradeSpeedup(PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot { get; set; }

		public IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingCargoOpenWorkbenchUpgradeSpeedup? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingCargoOpenWorkbenchUpgradeSpeedup(MainBuildingCargoOpenWorkbenchUpgradeSpeedup original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, out IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			UpgradeSlot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record CollectionTableUpgrade(CollectionTableUpgradeSlotDescription UpgradeSlotDescription, IPrimitiveModel<bool> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public CollectionTableUpgradeSlotDescription UpgradeSlotDescription { get; set; }

		public IPrimitiveModel<bool> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CollectionTableUpgrade? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CollectionTableUpgrade(CollectionTableUpgrade original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CollectionTableUpgradeSlotDescription UpgradeSlotDescription, out IPrimitiveModel<bool> SlotModel, out Vector3 Position)
		{
			UpgradeSlotDescription = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingCollectionTableUpgrade(OutbuildingSlotDescription OutbuildingSlot, CollectionTableUpgradeSlotDescription UpgradeSlotDescription, IPrimitiveModel<bool> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public CollectionTableUpgradeSlotDescription UpgradeSlotDescription { get; set; }

		public IPrimitiveModel<bool> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCollectionTableUpgrade? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCollectionTableUpgrade(OutbuildingCollectionTableUpgrade original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out CollectionTableUpgradeSlotDescription UpgradeSlotDescription, out IPrimitiveModel<bool> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			UpgradeSlotDescription = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MoneyWorkbenchUpgradeSpeedup(MoneyWorkbenchSpeedupUpgradeSlotDescription UpgradeSlotDescription, IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public MoneyWorkbenchSpeedupUpgradeSlotDescription UpgradeSlotDescription { get; set; }

		public IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MoneyWorkbenchUpgradeSpeedup? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MoneyWorkbenchUpgradeSpeedup(MoneyWorkbenchUpgradeSpeedup original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out MoneyWorkbenchSpeedupUpgradeSlotDescription UpgradeSlotDescription, out IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
		{
			UpgradeSlotDescription = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingCargoWorkbench(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, CargoWorkbenchTypeDescription WorkbenchSlotType, CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel, PlotSlotDescription PlotSlotDescription, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public CargoWorkbenchTypeDescription WorkbenchSlotType { get; set; }

		public CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel { get; set; }

		public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel { get; set; }

		public PlotSlotDescription PlotSlotDescription { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoWorkbench? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoWorkbench(OutbuildingCargoWorkbench original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoWorkbenchTypeDescription WorkbenchSlotType, out CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel, out CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel, out PlotSlotDescription PlotSlotDescription, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			WorkbenchSlotType = null;
			CargoOpenWorkbenchesModel = null;
			CargoExchangeWorkbenchesModel = null;
			PlotSlotDescription = null;
			Position = default;
		}
	}

	public record OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel { get; set; }

		public CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade { get; set; }

		public IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot(OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, out CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, out IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			CargoOpenWorkbenchSlotModel = null;
			CompatibleUpgrade = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingCargoOpenWorkbenchUpgradeSpeedup(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot { get; set; }

		public IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoOpenWorkbenchUpgradeSpeedup? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoOpenWorkbenchUpgradeSpeedup(OutbuildingCargoOpenWorkbenchUpgradeSpeedup original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, out IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			UpgradeSlot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingFirstAidCabinet(FirstAidCabinetSlotDescription Slot, IPrimitiveModel<FirstAidCabinetDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public FirstAidCabinetSlotDescription Slot { get; set; }

		public IPrimitiveModel<FirstAidCabinetDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingFirstAidCabinet? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingFirstAidCabinet(MainBuildingFirstAidCabinet original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out FirstAidCabinetSlotDescription Slot, out IPrimitiveModel<FirstAidCabinetDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingFirstAidCabinet(OutbuildingSlotDescription OutbuildingSlot, FirstAidCabinetSlotDescription Slot, IPrimitiveModel<FirstAidCabinetDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public FirstAidCabinetSlotDescription Slot { get; set; }

		public IPrimitiveModel<FirstAidCabinetDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingFirstAidCabinet? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingFirstAidCabinet(OutbuildingFirstAidCabinet original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out FirstAidCabinetSlotDescription Slot, out IPrimitiveModel<FirstAidCabinetDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingCargoExchangeWorkbenchSpeedupUpgrade(PlotBuildingCargoWorkbenchSlotDescription Slot, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingCargoExchangeWorkbenchSpeedupUpgrade? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingCargoExchangeWorkbenchSpeedupUpgrade(MainBuildingCargoExchangeWorkbenchSpeedupUpgrade original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade(PlotBuildingCargoWorkbenchSlotDescription Slot, IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels { get; set; }

		public IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade(MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, out IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
		{
			Slot = null;
			CargoExchangeWorkbenchSlotModels = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingCargoExchangeWorkbenchSpeedupUpgrade(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoExchangeWorkbenchSpeedupUpgrade? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoExchangeWorkbenchSpeedupUpgrade(OutbuildingCargoExchangeWorkbenchSpeedupUpgrade original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

		public IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels { get; set; }

		public IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade(OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, out IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			CargoExchangeWorkbenchSlotModels = null;
			SlotModel = null;
			Position = default;
		}
	}

	public record CryptoWorkbenchSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCryptoWorkbenchSlotDescription Slot { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CryptoWorkbenchSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CryptoWorkbenchSlot(CryptoWorkbenchSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
		{
			OutbuildingSlot = null;
			Slot = null;
			CryptoWorkbenchModels = null;
			Position = default;
		}
	}

	public record CryptoWorkbenchVideoCardSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, CryptoWorkbenchVideoCardSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot { get; set; }

		public CryptoWorkbenchVideoCardSlotDescription Slot { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CryptoWorkbenchVideoCardSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CryptoWorkbenchVideoCardSlot(CryptoWorkbenchVideoCardSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, out CryptoWorkbenchVideoCardSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
		{
			OutbuildingSlot = null;
			WorkbenchSlot = null;
			Slot = null;
			CryptoWorkbenchModels = null;
			Position = default;
		}
	}

	public record CryptoWorkbenchEfficiencyUpgradeSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, CryptoWorkbenchEfficiencyUpgradeSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot { get; set; }

		public CryptoWorkbenchEfficiencyUpgradeSlotDescription Slot { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CryptoWorkbenchEfficiencyUpgradeSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CryptoWorkbenchEfficiencyUpgradeSlot(CryptoWorkbenchEfficiencyUpgradeSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, out CryptoWorkbenchEfficiencyUpgradeSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
		{
			OutbuildingSlot = null;
			WorkbenchSlot = null;
			Slot = null;
			CryptoWorkbenchModels = null;
			Position = default;
		}
	}

	public record CryptoWorkbenchSpeedupUpgradeSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, CryptoWorkbenchSpeedupUpgradeSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot { get; set; }

		public CryptoWorkbenchSpeedupUpgradeSlotDescription Slot { get; set; }

		public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CryptoWorkbenchSpeedupUpgradeSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CryptoWorkbenchSpeedupUpgradeSlot(CryptoWorkbenchSpeedupUpgradeSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, out CryptoWorkbenchSpeedupUpgradeSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
		{
			OutbuildingSlot = null;
			WorkbenchSlot = null;
			Slot = null;
			CryptoWorkbenchModels = null;
			Position = default;
		}
	}

	public record OutbuildingCargoProductionWorkbenchSlot(PlotSlotDescription PlotSlot, OutbuildingSlotDescription OutbuildingSlot, CargoProductionWorkbenchSlotDescription Slot, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotSlotDescription PlotSlot { get; set; }

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public CargoProductionWorkbenchSlotDescription Slot { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoProductionWorkbenchSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoProductionWorkbenchSlot(OutbuildingCargoProductionWorkbenchSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotSlotDescription PlotSlot, out OutbuildingSlotDescription OutbuildingSlot, out CargoProductionWorkbenchSlotDescription Slot, out Vector3 Position)
		{
			PlotSlot = null;
			OutbuildingSlot = null;
			Slot = null;
			Position = default;
		}
	}

	public record OutbuildingCargoProductionWorkbenchUpgradeResultWeights(PlotSlotDescription PlotSlot, OutbuildingSlotDescription OutbuildingSlot, CargoProductionWorkbenchSlotDescription WorkbenchSlot, CargoProductionWorkbenchResultWeightsUpgradeSlotDescription Slot, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotSlotDescription PlotSlot { get; set; }

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public CargoProductionWorkbenchSlotDescription WorkbenchSlot { get; set; }

		public CargoProductionWorkbenchResultWeightsUpgradeSlotDescription Slot { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoProductionWorkbenchUpgradeResultWeights? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoProductionWorkbenchUpgradeResultWeights(OutbuildingCargoProductionWorkbenchUpgradeResultWeights original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotSlotDescription PlotSlot, out OutbuildingSlotDescription OutbuildingSlot, out CargoProductionWorkbenchSlotDescription WorkbenchSlot, out CargoProductionWorkbenchResultWeightsUpgradeSlotDescription Slot, out Vector3 Position)
		{
			PlotSlot = null;
			OutbuildingSlot = null;
			WorkbenchSlot = null;
			Slot = null;
			Position = default;
		}
	}

	public record OutbuildingCargoChargeWorkbenchSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, CargoChargeWorkbenchTypeDescription WorkbenchType, CargoChargeWorkbenchesModel CargoChargeWorkbenchesModel, PlotSlotDescription PlotSlotDescription, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot { get; set; }

		public CargoChargeWorkbenchTypeDescription WorkbenchType { get; set; }

		public CargoChargeWorkbenchesModel CargoChargeWorkbenchesModel { get; set; }

		public PlotSlotDescription PlotSlotDescription { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoChargeWorkbenchSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoChargeWorkbenchSlot(OutbuildingCargoChargeWorkbenchSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, out CargoChargeWorkbenchTypeDescription WorkbenchType, out CargoChargeWorkbenchesModel CargoChargeWorkbenchesModel, out PlotSlotDescription PlotSlotDescription, out Vector3 Position)
		{
			OutbuildingSlot = null;
			WorkbenchSlot = null;
			WorkbenchType = null;
			CargoChargeWorkbenchesModel = null;
			PlotSlotDescription = null;
			Position = default;
		}
	}

	public record OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot(PlotSlotDescription PlotSlot, OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, CargoChargeWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, Vector3 Position) : PlotBuilderSlotModel(null, null, default)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public PlotSlotDescription PlotSlot { get; set; }

		public OutbuildingSlotDescription OutbuildingSlot { get; set; }

		public PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot { get; set; }

		public CargoChargeWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot(OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot original)
			: base(null, null, default)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotSlotDescription PlotSlot, out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, out CargoChargeWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, out Vector3 Position)
		{
			PlotSlot = null;
			OutbuildingSlot = null;
			WorkbenchSlot = null;
			UpgradeSlot = null;
			Position = default;
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public PlotBuilderSlotTypeDescription SlotType { get; set; }

	public IIdentified SlotId { get; set; }

	public Vector3 Position { get; set; }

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
	public virtual bool Equals(PlotBuilderSlotModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PlotBuilderSlotModel(PlotBuilderSlotModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out PlotBuilderSlotTypeDescription SlotType, out IIdentified SlotId, out Vector3 Position)
	{
		SlotType = null;
		SlotId = null;
		Position = default;
	}
}
