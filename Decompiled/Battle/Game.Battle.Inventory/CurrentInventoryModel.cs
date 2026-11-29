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

namespace Game.Battle.Inventory;

public abstract record CurrentInventoryModel(InventoryDialogType Type)
{
	public interface IExternal
	{
		int EntityId { get; }
	}

	public interface IInventory
	{
		IInventoryModel InventoryModel { get; }
	}

	public record Inventory(IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IInventory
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

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(Inventory? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Inventory(Inventory original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IInventoryModel InventoryModel)
		{
			InventoryModel = null;
		}
	}

	public record Trunk(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public InventoryRevealIdModel RevealIdModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

		public TrunkModel TrunkModel { get; }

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
		public virtual bool Equals(Trunk? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Trunk(Trunk original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			RevealIdModel = null;
			InventoryModel = null;
		}
	}

	public record VehicleLoot(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public InventoryRevealIdModel RevealIdModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(VehicleLoot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected VehicleLoot(VehicleLoot original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			RevealIdModel = null;
			InventoryModel = null;
		}
	}

	public record StorageBox(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public InventoryRevealIdModel RevealIdModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(StorageBox? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StorageBox(StorageBox original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			RevealIdModel = null;
			InventoryModel = null;
		}
	}

	public record Shelving(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(Shelving? other)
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
			EntityId = default;
		}
	}

	public record MoneyWorkbench(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(MoneyWorkbench? other)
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
			EntityId = default;
		}
	}

	public record Loot(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public InventoryRevealIdModel RevealIdModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(Loot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Loot(Loot original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			RevealIdModel = null;
			InventoryModel = null;
		}
	}

	public record CarBench(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(CarBench? other)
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
			EntityId = default;
		}
	}

	public record HelicopterBench(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(HelicopterBench? other)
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
			EntityId = default;
		}
	}

	public record Builder(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(Builder? other)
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
			EntityId = default;
		}
	}

	public record Hood(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(Hood? other)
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
			EntityId = default;
		}
	}

	public record TrunkUpgrades(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(TrunkUpgrades? other)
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
			EntityId = default;
		}
	}

	public record PlotContainer(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public InventoryRevealIdModel RevealIdModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(PlotContainer? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotContainer(PlotContainer original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			RevealIdModel = null;
			InventoryModel = null;
		}
	}

	public record Undercarriage(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(Undercarriage? other)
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
			EntityId = default;
		}
	}

	public record Buyer : CurrentInventoryModel, IExternal, IInventory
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

		public int EntityId { get; }

		public int InventoryEntityId { get; }

		public IInventoryModel InventoryModel { get; }

		public Buyer(int entityId, int inventoryEntityId, BuyerEntityInventoryModel inventoryModel)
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

		[CompilerGenerated]
		public virtual bool Equals(Buyer? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Buyer(Buyer original)
			: base(InventoryDialogType.Inventory)
		{
		}
	}

	public record CopSalary(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public InventoryRevealIdModel RevealIdModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(CopSalary? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CopSalary(CopSalary original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			RevealIdModel = null;
			InventoryModel = null;
		}
	}

	public record PersonalRepository(int EntityId, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(PersonalRepository? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PersonalRepository(PersonalRepository original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			InventoryModel = null;
		}
	}

	public record PoliceBadgeRepository(int EntityId, IInventoryModel InventoryModel) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal, IInventory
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

		public IInventoryModel InventoryModel { get; set; }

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
		public virtual bool Equals(PoliceBadgeRepository? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PoliceBadgeRepository(PoliceBadgeRepository original)
			: base(InventoryDialogType.Inventory)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out IInventoryModel InventoryModel)
		{
			EntityId = default;
			InventoryModel = null;
		}
	}

	public record Trader : CurrentInventoryModel, IExternal, IInventory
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

		public TraderInventoryModel TraderModel { get; }

		public new LaptopDialogView.DialogType Type { get; }

		public int EntityId { get; }

		public IInventoryModel InventoryModel => null;

		public Trader(TraderInventoryModel traderModel, LaptopDialogView.DialogType type)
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

		[CompilerGenerated]
		public virtual bool Equals(Trader? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Trader(Trader original)
			: base(InventoryDialogType.Inventory)
		{
		}
	}

	public record CollectionTable : CurrentInventoryModel, IExternal, IInventory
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

		public CollectionInventoryModel CollectionModel { get; }

		public int EntityId { get; }

		public IInventoryModel InventoryModel => null;

		public EnumValue<CollectionTableSlotDescription> CollectionTableSlot { get; }

		public CollectionTable(ICollectionTableModel collectionModel)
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

		[CompilerGenerated]
		public virtual bool Equals(CollectionTable? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CollectionTable(CollectionTable original)
			: base(InventoryDialogType.Inventory)
		{
		}
	}

	public record PlotLoot : CurrentInventoryModel, IExternal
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

		public int EntityId { get; }

		public PlotLootDialogModel PlotLootDialogModel { get; }

		public bool TryGetCurrentPage(out IInventoryModel inventoryModel, out int entityId)
		{
			inventoryModel = null;
			entityId = default;
			return false;
		}

		public PlotLoot(int lootEntityId, PlotLootDialogModel plotLootDialogModel, InventoryDialogType dialogType)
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

		[CompilerGenerated]
		public virtual bool Equals(PlotLoot? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotLoot(PlotLoot original)
			: base(InventoryDialogType.Inventory)
		{
		}
	}

	public record RouletteInventory(int EntityId) : CurrentInventoryModel(InventoryDialogType.Inventory), IExternal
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
		public virtual bool Equals(RouletteInventory? other)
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
			EntityId = default;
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

	public InventoryDialogType Type { get; set; }

	public IRevealContainerModel RevealContainerModel { get; private set; }

	public void SetRevealContainerModel(IRevealContainerModel revealContainerModel)
	{
	}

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
	public virtual bool Equals(CurrentInventoryModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CurrentInventoryModel(CurrentInventoryModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out InventoryDialogType Type)
	{
		Type = default;
	}
}
