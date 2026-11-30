using System;
using System.Runtime.CompilerServices;
using System.Text;
using Core;
using Game.Battle.CollectionDialog;
using Game.Battle.Laptop;
using Game.Battle.PlotLoot.Dialog;
using Game.Battle.TraderInventory;
using Game.Battle.Trunk;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.BuyerEntityInventory;
using Models.Models.CollectionTableModel;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.References.Collection;

namespace Game.Battle.Inventory
{
	public abstract class CurrentInventoryModel : IEquatable<CurrentInventoryModel>
	{
		public interface IExternal
		{
			int EntityId { get; }
		}

		public interface IInventory
		{
			IInventoryModel InventoryModel { get; }
		}

		public class Inventory : CurrentInventoryModel, IInventory, IEquatable<Inventory>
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

			public IInventoryModel InventoryModel { get; set; }

			public Inventory(IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(Inventory left, Inventory right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Inventory left, Inventory right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Inventory other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Inventory([System.Runtime.CompilerServices.Nullable(1)] Inventory original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IInventoryModel InventoryModel)
			{
				InventoryModel = null;
			}
		}

		public class Trunk : CurrentInventoryModel, IExternal, IInventory, IEquatable<Trunk>
		{
			[CompilerGenerated]
			private readonly TrunkModel _003CTrunkModel_003Ek__BackingField;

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

			public int EntityId { get; set; }

			public InventoryRevealIdModel RevealIdModel { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public TrunkModel TrunkModel
			{
				[CompilerGenerated]
				get
				{
					return _003CTrunkModel_003Ek__BackingField;
				}
			}

			public Trunk(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(Trunk left, Trunk right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Trunk left, Trunk right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Trunk other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Trunk([System.Runtime.CompilerServices.Nullable(1)] Trunk original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				RevealIdModel = null;
				InventoryModel = null;
			}
		}

		public class VehicleLoot : CurrentInventoryModel, IExternal, IInventory, IEquatable<VehicleLoot>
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

			public int EntityId { get; set; }

			public InventoryRevealIdModel RevealIdModel { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public VehicleLoot(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(VehicleLoot left, VehicleLoot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(VehicleLoot left, VehicleLoot right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(VehicleLoot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected VehicleLoot([System.Runtime.CompilerServices.Nullable(1)] VehicleLoot original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				RevealIdModel = null;
				InventoryModel = null;
			}
		}

		public class StorageBox : CurrentInventoryModel, IExternal, IInventory, IEquatable<StorageBox>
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

			public int EntityId { get; set; }

			public InventoryRevealIdModel RevealIdModel { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public StorageBox(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(StorageBox left, StorageBox right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StorageBox left, StorageBox right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StorageBox other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StorageBox([System.Runtime.CompilerServices.Nullable(1)] StorageBox original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				RevealIdModel = null;
				InventoryModel = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Shelving : CurrentInventoryModel, IExternal, IEquatable<Shelving>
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

			public int EntityId { get; set; }

			public Shelving(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Shelving left, Shelving right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Shelving left, Shelving right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Shelving other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Shelving(Shelving original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class MoneyWorkbench : CurrentInventoryModel, IExternal, IEquatable<MoneyWorkbench>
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

			public int EntityId { get; set; }

			public MoneyWorkbench(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MoneyWorkbench left, MoneyWorkbench right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MoneyWorkbench left, MoneyWorkbench right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MoneyWorkbench other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MoneyWorkbench(MoneyWorkbench original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		public class Loot : CurrentInventoryModel, IExternal, IInventory, IEquatable<Loot>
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

			public int EntityId { get; set; }

			public InventoryRevealIdModel RevealIdModel { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public Loot(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(Loot left, Loot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Loot left, Loot right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Loot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Loot([System.Runtime.CompilerServices.Nullable(1)] Loot original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				RevealIdModel = null;
				InventoryModel = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class CarBench : CurrentInventoryModel, IExternal, IEquatable<CarBench>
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

			public int EntityId { get; set; }

			public CarBench(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CarBench left, CarBench right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CarBench left, CarBench right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CarBench other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CarBench(CarBench original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class HelicopterBench : CurrentInventoryModel, IExternal, IEquatable<HelicopterBench>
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

			public int EntityId { get; set; }

			public HelicopterBench(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(HelicopterBench left, HelicopterBench right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(HelicopterBench left, HelicopterBench right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(HelicopterBench other)
			{
				return false;
			}

			[CompilerGenerated]
			protected HelicopterBench(HelicopterBench original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Builder : CurrentInventoryModel, IExternal, IEquatable<Builder>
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

			public int EntityId { get; set; }

			public Builder(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Builder left, Builder right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Builder left, Builder right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Builder other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Builder(Builder original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Hood : CurrentInventoryModel, IExternal, IEquatable<Hood>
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

			public int EntityId { get; set; }

			public Hood(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Hood left, Hood right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Hood left, Hood right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Hood other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Hood(Hood original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class TrunkUpgrades : CurrentInventoryModel, IExternal, IEquatable<TrunkUpgrades>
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

			public int EntityId { get; set; }

			public TrunkUpgrades(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(TrunkUpgrades left, TrunkUpgrades right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(TrunkUpgrades left, TrunkUpgrades right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(TrunkUpgrades other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TrunkUpgrades(TrunkUpgrades original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		public class PlotContainer : CurrentInventoryModel, IExternal, IInventory, IEquatable<PlotContainer>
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

			public int EntityId { get; set; }

			public InventoryRevealIdModel RevealIdModel { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public PlotContainer(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(PlotContainer left, PlotContainer right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PlotContainer left, PlotContainer right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PlotContainer other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PlotContainer([System.Runtime.CompilerServices.Nullable(1)] PlotContainer original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				RevealIdModel = null;
				InventoryModel = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Undercarriage : CurrentInventoryModel, IExternal, IEquatable<Undercarriage>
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

			public int EntityId { get; set; }

			public Undercarriage(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Undercarriage left, Undercarriage right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Undercarriage left, Undercarriage right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Undercarriage other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Undercarriage(Undercarriage original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
			}
		}

		public class Buyer : CurrentInventoryModel, IExternal, IInventory, IEquatable<Buyer>
		{
			[CompilerGenerated]
			private readonly int _003CEntityId_003Ek__BackingField;

			[CompilerGenerated]
			private readonly int _003CInventoryEntityId_003Ek__BackingField;

			[CompilerGenerated]
			private readonly IInventoryModel _003CInventoryModel_003Ek__BackingField;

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

			public int EntityId
			{
				[CompilerGenerated]
				get
				{
					return _003CEntityId_003Ek__BackingField;
				}
			}

			public int InventoryEntityId
			{
				[CompilerGenerated]
				get
				{
					return _003CInventoryEntityId_003Ek__BackingField;
				}
			}

			public IInventoryModel InventoryModel
			{
				[CompilerGenerated]
				get
				{
					return _003CInventoryModel_003Ek__BackingField;
				}
			}

			public Buyer(int entityId, int inventoryEntityId, BuyerEntityInventoryModel inventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(Buyer left, Buyer right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Buyer left, Buyer right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Buyer other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Buyer([System.Runtime.CompilerServices.Nullable(1)] Buyer original)
				: base(InventoryDialogType.Inventory)
			{
			}
		}

		public class CopSalary : CurrentInventoryModel, IExternal, IInventory, IEquatable<CopSalary>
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

			public int EntityId { get; set; }

			public InventoryRevealIdModel RevealIdModel { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public CopSalary(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(CopSalary left, CopSalary right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CopSalary left, CopSalary right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CopSalary other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CopSalary([System.Runtime.CompilerServices.Nullable(1)] CopSalary original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				RevealIdModel = null;
				InventoryModel = null;
			}
		}

		public class PersonalRepository : CurrentInventoryModel, IExternal, IInventory, IEquatable<PersonalRepository>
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

			public int EntityId { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public PersonalRepository(int EntityId, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(PersonalRepository left, PersonalRepository right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PersonalRepository left, PersonalRepository right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PersonalRepository other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PersonalRepository([System.Runtime.CompilerServices.Nullable(1)] PersonalRepository original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				InventoryModel = null;
			}
		}

		public class PoliceBadgeRepository : CurrentInventoryModel, IExternal, IInventory, IEquatable<PoliceBadgeRepository>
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

			public int EntityId { get; set; }

			public IInventoryModel InventoryModel { get; set; }

			public PoliceBadgeRepository(int EntityId, IInventoryModel InventoryModel)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(PoliceBadgeRepository left, PoliceBadgeRepository right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PoliceBadgeRepository left, PoliceBadgeRepository right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PoliceBadgeRepository other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PoliceBadgeRepository([System.Runtime.CompilerServices.Nullable(1)] PoliceBadgeRepository original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId, out IInventoryModel InventoryModel)
			{
				EntityId = default(int);
				InventoryModel = null;
			}
		}

		public class Trader : CurrentInventoryModel, IExternal, IInventory, IEquatable<Trader>
		{
			[CompilerGenerated]
			private readonly TraderInventoryModel _003CTraderModel_003Ek__BackingField;

			[CompilerGenerated]
			private new readonly LaptopDialogView.DialogType _003CType_003Ek__BackingField;

			[CompilerGenerated]
			private readonly int _003CEntityId_003Ek__BackingField;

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

			public TraderInventoryModel TraderModel
			{
				[CompilerGenerated]
				get
				{
					return _003CTraderModel_003Ek__BackingField;
				}
			}

			public new LaptopDialogView.DialogType Type
			{
				[CompilerGenerated]
				get
				{
					return _003CType_003Ek__BackingField;
				}
			}

			public int EntityId
			{
				[CompilerGenerated]
				get
				{
					return _003CEntityId_003Ek__BackingField;
				}
			}

			public IInventoryModel InventoryModel
			{
				get
				{
					return null;
				}
			}

			public Trader(TraderInventoryModel traderModel, LaptopDialogView.DialogType type)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(Trader left, Trader right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Trader left, Trader right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Trader other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Trader([System.Runtime.CompilerServices.Nullable(1)] Trader original)
				: base(InventoryDialogType.Inventory)
			{
			}
		}

		public class CollectionTable : CurrentInventoryModel, IExternal, IInventory, IEquatable<CollectionTable>
		{
			[CompilerGenerated]
			private readonly CollectionInventoryModel _003CCollectionModel_003Ek__BackingField;

			[CompilerGenerated]
			private readonly int _003CEntityId_003Ek__BackingField;

			[CompilerGenerated]
			private readonly EnumValue<CollectionTableSlotDescription> _003CCollectionTableSlot_003Ek__BackingField;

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

			public CollectionInventoryModel CollectionModel
			{
				[CompilerGenerated]
				get
				{
					return _003CCollectionModel_003Ek__BackingField;
				}
			}

			public int EntityId
			{
				[CompilerGenerated]
				get
				{
					return _003CEntityId_003Ek__BackingField;
				}
			}

			public IInventoryModel InventoryModel
			{
				get
				{
					return null;
				}
			}

			public EnumValue<CollectionTableSlotDescription> CollectionTableSlot
			{
				[CompilerGenerated]
				get
				{
					return _003CCollectionTableSlot_003Ek__BackingField;
				}
			}

			public CollectionTable(ICollectionTableModel collectionModel)
				: base(InventoryDialogType.Inventory)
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
			public sealed override bool Equals(CurrentInventoryModel other)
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
				: base(InventoryDialogType.Inventory)
			{
			}
		}

		public class PlotLoot : CurrentInventoryModel, IExternal, IEquatable<PlotLoot>
		{
			[CompilerGenerated]
			private readonly int _003CEntityId_003Ek__BackingField;

			[CompilerGenerated]
			private readonly PlotLootDialogModel _003CPlotLootDialogModel_003Ek__BackingField;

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

			public int EntityId
			{
				[CompilerGenerated]
				get
				{
					return _003CEntityId_003Ek__BackingField;
				}
			}

			public PlotLootDialogModel PlotLootDialogModel
			{
				[CompilerGenerated]
				get
				{
					return _003CPlotLootDialogModel_003Ek__BackingField;
				}
			}

			public bool TryGetCurrentPage(out IInventoryModel inventoryModel, out int entityId)
			{
				inventoryModel = null;
				entityId = default(int);
				return false;
			}

			public PlotLoot(int lootEntityId, PlotLootDialogModel plotLootDialogModel, InventoryDialogType dialogType)
				: base(InventoryDialogType.Inventory)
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
			public static bool operator !=(PlotLoot left, PlotLoot right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PlotLoot left, PlotLoot right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PlotLoot other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PlotLoot([System.Runtime.CompilerServices.Nullable(1)] PlotLoot original)
				: base(InventoryDialogType.Inventory)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class RouletteInventory : CurrentInventoryModel, IExternal, IEquatable<RouletteInventory>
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

			public int EntityId { get; set; }

			public RouletteInventory(int EntityId)
				: base(InventoryDialogType.Inventory)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RouletteInventory left, RouletteInventory right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RouletteInventory left, RouletteInventory right)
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
			public sealed override bool Equals(CurrentInventoryModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RouletteInventory other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RouletteInventory(RouletteInventory original)
				: base(InventoryDialogType.Inventory)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int EntityId)
			{
				EntityId = default(int);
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

		public InventoryDialogType Type { get; set; }

		public IRevealContainerModel RevealContainerModel { get; private set; }

		protected CurrentInventoryModel(InventoryDialogType Type)
		{
		}

		public void SetRevealContainerModel(IRevealContainerModel revealContainerModel)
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
		public static bool operator !=(CurrentInventoryModel left, CurrentInventoryModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CurrentInventoryModel left, CurrentInventoryModel right)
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
		public virtual bool Equals(CurrentInventoryModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CurrentInventoryModel([System.Runtime.CompilerServices.Nullable(1)] CurrentInventoryModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out InventoryDialogType Type)
		{
			Type = default(InventoryDialogType);
		}
	}
}
