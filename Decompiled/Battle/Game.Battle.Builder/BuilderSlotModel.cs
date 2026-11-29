using Game.Battle.Inventory;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Builder;

public abstract class BuilderSlotModel : IItemSlotModel
{
	public BuilderSlotViewDescription SlotViewDescription { get; }

	public int EntityId { get; }

	public abstract InventoryItemDescription InventoryItemDescription { get; }

	public IInventoryItemModel InventoryItemModel { get; }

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
