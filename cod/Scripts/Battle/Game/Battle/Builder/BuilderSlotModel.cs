using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public abstract class BuilderSlotModel : IItemSlotModel
	{
		[CompilerGenerated]
		private readonly BuilderSlotViewDescription _003CSlotViewDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CInventoryItemModel_003Ek__BackingField;

		public BuilderSlotViewDescription SlotViewDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotViewDescription_003Ek__BackingField;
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

		public abstract InventoryItemDescription InventoryItemDescription { get; }

		public IInventoryItemModel InventoryItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemModel_003Ek__BackingField;
			}
		}

		public abstract bool CheckType(InventoryItemDescription itemDescription);

		public abstract bool CheckCooldown(long now);

		public abstract bool IsBlockedByBreachedObjects(long now);

		public abstract bool IsBlockedByLootObjects(long now);

		public abstract bool CheckShowModalOnMove(long now);

		public abstract bool IsBlockedByRaidLock(long now);

		protected BuilderSlotModel(int entityId, BuilderSlotViewDescription slotViewDescription)
		{
		}

		public virtual IItemMoveContext CreateMoveContext()
		{
			return null;
		}
	}
}
