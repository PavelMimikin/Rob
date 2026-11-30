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

namespace Models.Models.BuilderSlotModel
{
	public abstract class PlotBuilderSlotModel : IEquatable<PlotBuilderSlotModel>
	{
		public class MainBuilding : PlotBuilderSlotModel, IEquatable<MainBuilding>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IPrimitiveModel<MainBuildingDescription> SlotModel { get; set; }

			public MainBuilding(IPrimitiveModel<MainBuildingDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuilding left, MainBuilding right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuilding left, MainBuilding right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuilding other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuilding([System.Runtime.CompilerServices.Nullable(1)] MainBuilding original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IPrimitiveModel<MainBuildingDescription> SlotModel, out Vector3 Position)
			{
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class CompoundWall : PlotBuilderSlotModel, IEquatable<CompoundWall>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IPrimitiveModel<CompoundWallDescription> SlotModel { get; set; }

			public CompoundWall(IPrimitiveModel<CompoundWallDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CompoundWall left, CompoundWall right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CompoundWall left, CompoundWall right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CompoundWall other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CompoundWall([System.Runtime.CompilerServices.Nullable(1)] CompoundWall original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IPrimitiveModel<CompoundWallDescription> SlotModel, out Vector3 Position)
			{
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class Outbuilding : PlotBuilderSlotModel, IEquatable<Outbuilding>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription SlotDescription { get; set; }

			public IPrimitiveModel<OutbuildingDescription> SlotModel { get; set; }

			public Outbuilding(OutbuildingSlotDescription SlotDescription, IPrimitiveModel<OutbuildingDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Outbuilding left, Outbuilding right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Outbuilding left, Outbuilding right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Outbuilding other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Outbuilding([System.Runtime.CompilerServices.Nullable(1)] Outbuilding original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription SlotDescription, out IPrimitiveModel<OutbuildingDescription> SlotModel, out Vector3 Position)
			{
				SlotDescription = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class CollectionTable : PlotBuilderSlotModel, IEquatable<CollectionTable>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IPrimitiveModel<CollectionTableDescription> SlotModel { get; set; }

			public CollectionTable(IPrimitiveModel<CollectionTableDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CollectionTable left, CollectionTable right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CollectionTable left, CollectionTable right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CollectionTable other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CollectionTable([System.Runtime.CompilerServices.Nullable(1)] CollectionTable original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IPrimitiveModel<CollectionTableDescription> SlotModel, out Vector3 Position)
			{
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCollectionTable : PlotBuilderSlotModel, IEquatable<OutbuildingCollectionTable>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public IPrimitiveModel<CollectionTableDescription> SlotModel { get; set; }

			public OutbuildingCollectionTable(OutbuildingSlotDescription OutbuildingSlot, IPrimitiveModel<CollectionTableDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCollectionTable left, OutbuildingCollectionTable right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCollectionTable left, OutbuildingCollectionTable right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCollectionTable other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCollectionTable([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCollectionTable original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out IPrimitiveModel<CollectionTableDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingCargoWorkbench : PlotBuilderSlotModel, IEquatable<MainBuildingCargoWorkbench>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public MainBuildingCargoWorkbench(PlotBuildingCargoWorkbenchSlotDescription Slot, CargoWorkbenchTypeDescription WorkbenchSlotType, CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel, PlotSlotDescription PlotSlotDescription, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingCargoWorkbench left, MainBuildingCargoWorkbench right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingCargoWorkbench left, MainBuildingCargoWorkbench right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingCargoWorkbench other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingCargoWorkbench([System.Runtime.CompilerServices.Nullable(1)] MainBuildingCargoWorkbench original)
				: base(null, null, default(Vector3))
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
				Position = default(Vector3);
			}
		}

		public class MainBuildingStorage : PlotBuilderSlotModel, IEquatable<MainBuildingStorage>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public StorageSlotDescription Slot { get; set; }

			public IPrimitiveModel<StorageDescription> SlotModel { get; set; }

			public MainBuildingStorage(StorageSlotDescription Slot, IPrimitiveModel<StorageDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingStorage left, MainBuildingStorage right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingStorage left, MainBuildingStorage right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingStorage other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingStorage([System.Runtime.CompilerServices.Nullable(1)] MainBuildingStorage original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out StorageSlotDescription Slot, out IPrimitiveModel<StorageDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingShelving : PlotBuilderSlotModel, IEquatable<MainBuildingShelving>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public ShelvingSlotDescription Slot { get; set; }

			public IPrimitiveModel<ShelvingDescription> SlotModel { get; set; }

			public MainBuildingShelving(ShelvingSlotDescription Slot, IPrimitiveModel<ShelvingDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingShelving left, MainBuildingShelving right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingShelving left, MainBuildingShelving right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingShelving other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingShelving([System.Runtime.CompilerServices.Nullable(1)] MainBuildingShelving original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ShelvingSlotDescription Slot, out IPrimitiveModel<ShelvingDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingStorage : PlotBuilderSlotModel, IEquatable<OutbuildingStorage>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public StorageSlotDescription Slot { get; set; }

			public IPrimitiveModel<StorageDescription> SlotModel { get; set; }

			public OutbuildingStorage(OutbuildingSlotDescription OutbuildingSlot, StorageSlotDescription Slot, IPrimitiveModel<StorageDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingStorage left, OutbuildingStorage right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingStorage left, OutbuildingStorage right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingStorage other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingStorage([System.Runtime.CompilerServices.Nullable(1)] OutbuildingStorage original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out StorageSlotDescription Slot, out IPrimitiveModel<StorageDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingShelving : PlotBuilderSlotModel, IEquatable<OutbuildingShelving>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public ShelvingSlotDescription Slot { get; set; }

			public IPrimitiveModel<ShelvingDescription> SlotModel { get; set; }

			public OutbuildingShelving(OutbuildingSlotDescription OutbuildingSlot, ShelvingSlotDescription Slot, IPrimitiveModel<ShelvingDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingShelving left, OutbuildingShelving right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingShelving left, OutbuildingShelving right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingShelving other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingShelving([System.Runtime.CompilerServices.Nullable(1)] OutbuildingShelving original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out ShelvingSlotDescription Slot, out IPrimitiveModel<ShelvingDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot : PlotBuilderSlotModel, IEquatable<MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot(PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot left, MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot left, MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot([System.Runtime.CompilerServices.Nullable(1)] MainBuildingCargoOpenWorkbenchUpgradeAdditionalSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, out CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, out IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				CargoOpenWorkbenchSlotModel = null;
				CompatibleUpgrade = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingCargoOpenWorkbenchUpgradeSpeedup : PlotBuilderSlotModel, IEquatable<MainBuildingCargoOpenWorkbenchUpgradeSpeedup>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

			public CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot { get; set; }

			public IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

			public MainBuildingCargoOpenWorkbenchUpgradeSpeedup(PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingCargoOpenWorkbenchUpgradeSpeedup left, MainBuildingCargoOpenWorkbenchUpgradeSpeedup right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingCargoOpenWorkbenchUpgradeSpeedup left, MainBuildingCargoOpenWorkbenchUpgradeSpeedup right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingCargoOpenWorkbenchUpgradeSpeedup other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingCargoOpenWorkbenchUpgradeSpeedup([System.Runtime.CompilerServices.Nullable(1)] MainBuildingCargoOpenWorkbenchUpgradeSpeedup original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, out IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				UpgradeSlot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class CollectionTableUpgrade : PlotBuilderSlotModel, IEquatable<CollectionTableUpgrade>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public CollectionTableUpgradeSlotDescription UpgradeSlotDescription { get; set; }

			public IPrimitiveModel<bool> SlotModel { get; set; }

			public CollectionTableUpgrade(CollectionTableUpgradeSlotDescription UpgradeSlotDescription, IPrimitiveModel<bool> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CollectionTableUpgrade left, CollectionTableUpgrade right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CollectionTableUpgrade left, CollectionTableUpgrade right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CollectionTableUpgrade other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CollectionTableUpgrade([System.Runtime.CompilerServices.Nullable(1)] CollectionTableUpgrade original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out CollectionTableUpgradeSlotDescription UpgradeSlotDescription, out IPrimitiveModel<bool> SlotModel, out Vector3 Position)
			{
				UpgradeSlotDescription = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCollectionTableUpgrade : PlotBuilderSlotModel, IEquatable<OutbuildingCollectionTableUpgrade>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public CollectionTableUpgradeSlotDescription UpgradeSlotDescription { get; set; }

			public IPrimitiveModel<bool> SlotModel { get; set; }

			public OutbuildingCollectionTableUpgrade(OutbuildingSlotDescription OutbuildingSlot, CollectionTableUpgradeSlotDescription UpgradeSlotDescription, IPrimitiveModel<bool> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCollectionTableUpgrade left, OutbuildingCollectionTableUpgrade right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCollectionTableUpgrade left, OutbuildingCollectionTableUpgrade right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCollectionTableUpgrade other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCollectionTableUpgrade([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCollectionTableUpgrade original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out CollectionTableUpgradeSlotDescription UpgradeSlotDescription, out IPrimitiveModel<bool> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				UpgradeSlotDescription = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MoneyWorkbenchUpgradeSpeedup : PlotBuilderSlotModel, IEquatable<MoneyWorkbenchUpgradeSpeedup>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public MoneyWorkbenchSpeedupUpgradeSlotDescription UpgradeSlotDescription { get; set; }

			public IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

			public MoneyWorkbenchUpgradeSpeedup(MoneyWorkbenchSpeedupUpgradeSlotDescription UpgradeSlotDescription, IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MoneyWorkbenchUpgradeSpeedup left, MoneyWorkbenchUpgradeSpeedup right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MoneyWorkbenchUpgradeSpeedup left, MoneyWorkbenchUpgradeSpeedup right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MoneyWorkbenchUpgradeSpeedup other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MoneyWorkbenchUpgradeSpeedup([System.Runtime.CompilerServices.Nullable(1)] MoneyWorkbenchUpgradeSpeedup original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out MoneyWorkbenchSpeedupUpgradeSlotDescription UpgradeSlotDescription, out IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
			{
				UpgradeSlotDescription = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoWorkbench : PlotBuilderSlotModel, IEquatable<OutbuildingCargoWorkbench>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoWorkbench(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, CargoWorkbenchTypeDescription WorkbenchSlotType, CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel, PlotSlotDescription PlotSlotDescription, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoWorkbench left, OutbuildingCargoWorkbench right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoWorkbench left, OutbuildingCargoWorkbench right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoWorkbench other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoWorkbench([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoWorkbench original)
				: base(null, null, default(Vector3))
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
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot : PlotBuilderSlotModel, IEquatable<OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSlotModel CargoOpenWorkbenchSlotModel, CargoOpenWorkbenchAdditionalSlotUpgradeDescription CompatibleUpgrade, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot left, OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot left, OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoOpenWorkbenchUpgradeAdditionalSlot original)
				: base(null, null, default(Vector3))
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
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoOpenWorkbenchUpgradeSpeedup : PlotBuilderSlotModel, IEquatable<OutbuildingCargoOpenWorkbenchUpgradeSpeedup>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoOpenWorkbenchUpgradeSpeedup(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoOpenWorkbenchUpgradeSpeedup left, OutbuildingCargoOpenWorkbenchUpgradeSpeedup right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoOpenWorkbenchUpgradeSpeedup left, OutbuildingCargoOpenWorkbenchUpgradeSpeedup right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoOpenWorkbenchUpgradeSpeedup other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoOpenWorkbenchUpgradeSpeedup([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoOpenWorkbenchUpgradeSpeedup original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out CargoOpenWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, out IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				UpgradeSlot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingFirstAidCabinet : PlotBuilderSlotModel, IEquatable<MainBuildingFirstAidCabinet>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public FirstAidCabinetSlotDescription Slot { get; set; }

			public IPrimitiveModel<FirstAidCabinetDescription> SlotModel { get; set; }

			public MainBuildingFirstAidCabinet(FirstAidCabinetSlotDescription Slot, IPrimitiveModel<FirstAidCabinetDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingFirstAidCabinet left, MainBuildingFirstAidCabinet right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingFirstAidCabinet left, MainBuildingFirstAidCabinet right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingFirstAidCabinet other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingFirstAidCabinet([System.Runtime.CompilerServices.Nullable(1)] MainBuildingFirstAidCabinet original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out FirstAidCabinetSlotDescription Slot, out IPrimitiveModel<FirstAidCabinetDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingFirstAidCabinet : PlotBuilderSlotModel, IEquatable<OutbuildingFirstAidCabinet>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public FirstAidCabinetSlotDescription Slot { get; set; }

			public IPrimitiveModel<FirstAidCabinetDescription> SlotModel { get; set; }

			public OutbuildingFirstAidCabinet(OutbuildingSlotDescription OutbuildingSlot, FirstAidCabinetSlotDescription Slot, IPrimitiveModel<FirstAidCabinetDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingFirstAidCabinet left, OutbuildingFirstAidCabinet right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingFirstAidCabinet left, OutbuildingFirstAidCabinet right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingFirstAidCabinet other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingFirstAidCabinet([System.Runtime.CompilerServices.Nullable(1)] OutbuildingFirstAidCabinet original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out FirstAidCabinetSlotDescription Slot, out IPrimitiveModel<FirstAidCabinetDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingCargoExchangeWorkbenchSpeedupUpgrade : PlotBuilderSlotModel, IEquatable<MainBuildingCargoExchangeWorkbenchSpeedupUpgrade>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

			public IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

			public MainBuildingCargoExchangeWorkbenchSpeedupUpgrade(PlotBuildingCargoWorkbenchSlotDescription Slot, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingCargoExchangeWorkbenchSpeedupUpgrade left, MainBuildingCargoExchangeWorkbenchSpeedupUpgrade right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingCargoExchangeWorkbenchSpeedupUpgrade left, MainBuildingCargoExchangeWorkbenchSpeedupUpgrade right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingCargoExchangeWorkbenchSpeedupUpgrade other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingCargoExchangeWorkbenchSpeedupUpgrade([System.Runtime.CompilerServices.Nullable(1)] MainBuildingCargoExchangeWorkbenchSpeedupUpgrade original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade : PlotBuilderSlotModel, IEquatable<MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

			public IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels { get; set; }

			public IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel { get; set; }

			public MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade(PlotBuildingCargoWorkbenchSlotDescription Slot, IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade left, MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade left, MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade([System.Runtime.CompilerServices.Nullable(1)] MainBuildingCargoExchangeWorkbenchAdditionalSlotUpgrade original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotBuildingCargoWorkbenchSlotDescription Slot, out IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, out IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
			{
				Slot = null;
				CargoExchangeWorkbenchSlotModels = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoExchangeWorkbenchSpeedupUpgrade : PlotBuilderSlotModel, IEquatable<OutbuildingCargoExchangeWorkbenchSpeedupUpgrade>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public PlotBuildingCargoWorkbenchSlotDescription Slot { get; set; }

			public IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel { get; set; }

			public OutbuildingCargoExchangeWorkbenchSpeedupUpgrade(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoExchangeWorkbenchSpeedupUpgrade left, OutbuildingCargoExchangeWorkbenchSpeedupUpgrade right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoExchangeWorkbenchSpeedupUpgrade left, OutbuildingCargoExchangeWorkbenchSpeedupUpgrade right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoExchangeWorkbenchSpeedupUpgrade other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoExchangeWorkbenchSpeedupUpgrade([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoExchangeWorkbenchSpeedupUpgrade original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade : PlotBuilderSlotModel, IEquatable<OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoWorkbenchSlotDescription Slot, IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade left, OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade left, OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoExchangeWorkbenchAdditionalSlotUpgrade original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoWorkbenchSlotDescription Slot, out IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlotModels, out IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> SlotModel, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				CargoExchangeWorkbenchSlotModels = null;
				SlotModel = null;
				Position = default(Vector3);
			}
		}

		public class CryptoWorkbenchSlot : PlotBuilderSlotModel, IEquatable<CryptoWorkbenchSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public PlotBuildingCryptoWorkbenchSlotDescription Slot { get; set; }

			public IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels { get; set; }

			public CryptoWorkbenchSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CryptoWorkbenchSlot left, CryptoWorkbenchSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CryptoWorkbenchSlot left, CryptoWorkbenchSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CryptoWorkbenchSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CryptoWorkbenchSlot([System.Runtime.CompilerServices.Nullable(1)] CryptoWorkbenchSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
			{
				OutbuildingSlot = null;
				Slot = null;
				CryptoWorkbenchModels = null;
				Position = default(Vector3);
			}
		}

		public class CryptoWorkbenchVideoCardSlot : PlotBuilderSlotModel, IEquatable<CryptoWorkbenchVideoCardSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public CryptoWorkbenchVideoCardSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, CryptoWorkbenchVideoCardSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CryptoWorkbenchVideoCardSlot left, CryptoWorkbenchVideoCardSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CryptoWorkbenchVideoCardSlot left, CryptoWorkbenchVideoCardSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CryptoWorkbenchVideoCardSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CryptoWorkbenchVideoCardSlot([System.Runtime.CompilerServices.Nullable(1)] CryptoWorkbenchVideoCardSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, out CryptoWorkbenchVideoCardSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
			{
				OutbuildingSlot = null;
				WorkbenchSlot = null;
				Slot = null;
				CryptoWorkbenchModels = null;
				Position = default(Vector3);
			}
		}

		public class CryptoWorkbenchEfficiencyUpgradeSlot : PlotBuilderSlotModel, IEquatable<CryptoWorkbenchEfficiencyUpgradeSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public CryptoWorkbenchEfficiencyUpgradeSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, CryptoWorkbenchEfficiencyUpgradeSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CryptoWorkbenchEfficiencyUpgradeSlot left, CryptoWorkbenchEfficiencyUpgradeSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CryptoWorkbenchEfficiencyUpgradeSlot left, CryptoWorkbenchEfficiencyUpgradeSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CryptoWorkbenchEfficiencyUpgradeSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CryptoWorkbenchEfficiencyUpgradeSlot([System.Runtime.CompilerServices.Nullable(1)] CryptoWorkbenchEfficiencyUpgradeSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, out CryptoWorkbenchEfficiencyUpgradeSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
			{
				OutbuildingSlot = null;
				WorkbenchSlot = null;
				Slot = null;
				CryptoWorkbenchModels = null;
				Position = default(Vector3);
			}
		}

		public class CryptoWorkbenchSpeedupUpgradeSlot : PlotBuilderSlotModel, IEquatable<CryptoWorkbenchSpeedupUpgradeSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public CryptoWorkbenchSpeedupUpgradeSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, CryptoWorkbenchSpeedupUpgradeSlotDescription Slot, IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CryptoWorkbenchSpeedupUpgradeSlot left, CryptoWorkbenchSpeedupUpgradeSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CryptoWorkbenchSpeedupUpgradeSlot left, CryptoWorkbenchSpeedupUpgradeSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CryptoWorkbenchSpeedupUpgradeSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CryptoWorkbenchSpeedupUpgradeSlot([System.Runtime.CompilerServices.Nullable(1)] CryptoWorkbenchSpeedupUpgradeSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCryptoWorkbenchSlotDescription WorkbenchSlot, out CryptoWorkbenchSpeedupUpgradeSlotDescription Slot, out IReadOnlyDictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels, out Vector3 Position)
			{
				OutbuildingSlot = null;
				WorkbenchSlot = null;
				Slot = null;
				CryptoWorkbenchModels = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoProductionWorkbenchSlot : PlotBuilderSlotModel, IEquatable<OutbuildingCargoProductionWorkbenchSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public PlotSlotDescription PlotSlot { get; set; }

			public OutbuildingSlotDescription OutbuildingSlot { get; set; }

			public CargoProductionWorkbenchSlotDescription Slot { get; set; }

			public OutbuildingCargoProductionWorkbenchSlot(PlotSlotDescription PlotSlot, OutbuildingSlotDescription OutbuildingSlot, CargoProductionWorkbenchSlotDescription Slot, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoProductionWorkbenchSlot left, OutbuildingCargoProductionWorkbenchSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoProductionWorkbenchSlot left, OutbuildingCargoProductionWorkbenchSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoProductionWorkbenchSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoProductionWorkbenchSlot([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoProductionWorkbenchSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotSlotDescription PlotSlot, out OutbuildingSlotDescription OutbuildingSlot, out CargoProductionWorkbenchSlotDescription Slot, out Vector3 Position)
			{
				PlotSlot = null;
				OutbuildingSlot = null;
				Slot = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoProductionWorkbenchUpgradeResultWeights : PlotBuilderSlotModel, IEquatable<OutbuildingCargoProductionWorkbenchUpgradeResultWeights>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoProductionWorkbenchUpgradeResultWeights(PlotSlotDescription PlotSlot, OutbuildingSlotDescription OutbuildingSlot, CargoProductionWorkbenchSlotDescription WorkbenchSlot, CargoProductionWorkbenchResultWeightsUpgradeSlotDescription Slot, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoProductionWorkbenchUpgradeResultWeights left, OutbuildingCargoProductionWorkbenchUpgradeResultWeights right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoProductionWorkbenchUpgradeResultWeights left, OutbuildingCargoProductionWorkbenchUpgradeResultWeights right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoProductionWorkbenchUpgradeResultWeights other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoProductionWorkbenchUpgradeResultWeights([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoProductionWorkbenchUpgradeResultWeights original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotSlotDescription PlotSlot, out OutbuildingSlotDescription OutbuildingSlot, out CargoProductionWorkbenchSlotDescription WorkbenchSlot, out CargoProductionWorkbenchResultWeightsUpgradeSlotDescription Slot, out Vector3 Position)
			{
				PlotSlot = null;
				OutbuildingSlot = null;
				WorkbenchSlot = null;
				Slot = null;
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoChargeWorkbenchSlot : PlotBuilderSlotModel, IEquatable<OutbuildingCargoChargeWorkbenchSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoChargeWorkbenchSlot(OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, CargoChargeWorkbenchTypeDescription WorkbenchType, CargoChargeWorkbenchesModel CargoChargeWorkbenchesModel, PlotSlotDescription PlotSlotDescription, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoChargeWorkbenchSlot left, OutbuildingCargoChargeWorkbenchSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoChargeWorkbenchSlot left, OutbuildingCargoChargeWorkbenchSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoChargeWorkbenchSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoChargeWorkbenchSlot([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoChargeWorkbenchSlot original)
				: base(null, null, default(Vector3))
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
				Position = default(Vector3);
			}
		}

		public class OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot : PlotBuilderSlotModel, IEquatable<OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot(PlotSlotDescription PlotSlot, OutbuildingSlotDescription OutbuildingSlot, PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, CargoChargeWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, Vector3 Position)
				: base(null, null, default(Vector3))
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot left, OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot left, OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot right)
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
			public sealed override bool Equals(PlotBuilderSlotModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot([System.Runtime.CompilerServices.Nullable(1)] OutbuildingCargoChargeWorkbenchSpeedupUpgradeSlot original)
				: base(null, null, default(Vector3))
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotSlotDescription PlotSlot, out OutbuildingSlotDescription OutbuildingSlot, out PlotBuildingCargoChargeWorkbenchSlotDescription WorkbenchSlot, out CargoChargeWorkbenchSpeedupUpgradeSlotDescription UpgradeSlot, out Vector3 Position)
			{
				PlotSlot = null;
				OutbuildingSlot = null;
				WorkbenchSlot = null;
				UpgradeSlot = null;
				Position = default(Vector3);
			}
		}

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

		public PlotBuilderSlotTypeDescription SlotType { get; set; }

		public IIdentified SlotId { get; set; }

		public Vector3 Position { get; set; }

		protected PlotBuilderSlotModel(PlotBuilderSlotTypeDescription SlotType, IIdentified SlotId, Vector3 Position)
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
		public static bool operator !=(PlotBuilderSlotModel left, PlotBuilderSlotModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PlotBuilderSlotModel left, PlotBuilderSlotModel right)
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
		public virtual bool Equals(PlotBuilderSlotModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotBuilderSlotModel([System.Runtime.CompilerServices.Nullable(1)] PlotBuilderSlotModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotBuilderSlotTypeDescription SlotType, out IIdentified SlotId, out Vector3 Position)
		{
			SlotType = null;
			SlotId = null;
			Position = default(Vector3);
		}
	}
}
