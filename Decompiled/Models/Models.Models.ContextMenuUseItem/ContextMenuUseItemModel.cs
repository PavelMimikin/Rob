using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.ContextMenuUseItem;

public class ContextMenuUseItemModel
{
	private readonly IPrimitiveData<ItemActionTypeDescription> _contextMenuUseItemActionType;

	private readonly IPrimitiveData<QuickSlotDescription> _rememberedQuickSlot;

	private readonly IPrimitiveData<InventorySlotDescription> _targetInventorySlot;

	private const int _logsLimit = 10;

	private readonly Queue<string> _logs;

	public bool IsUsed { get; set; }

	public bool IsActive => false;

	public ItemActionTypeDescription ItemActionType => null;

	public QuickSlotDescription RememberedQuickSlot => null;

	public InventorySlotDescription InventorySlotTarget => null;

	public ContextMenuUseItemModel(IPrimitiveData<ItemActionTypeDescription> contextMenuUseItemActionType, IPrimitiveData<QuickSlotDescription> rememberedQuickSlot, IPrimitiveData<InventorySlotDescription> targetInventorySlot)
	{
	}

	public void Set(ItemActionTypeDescription itemActionType, QuickSlotDescription rememberedQuickSlot, InventorySlotDescription inventorySlotTarget)
	{
	}

	public void Unset()
	{
	}

	private void AddLog(string message)
	{
	}

	public string GetLogs()
	{
		return null;
	}
}
