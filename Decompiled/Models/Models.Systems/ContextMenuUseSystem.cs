using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.ContextMenuUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.Sprint;
using Models.References.Inventory;

namespace Models.Systems;

public class ContextMenuUseSystem : System<(SelectedQuickSlotModel selectedQuickSlot, QuickSlotSelectProgressModel quickSlotSelectProgress, ContextMenuUseItemModel contextMenuUseItemModel, ItemActionProcessModel itemActionProcess, RequestModel<ItemActionTypeDescription> itemActionRequest, RequestModel<QuickSlotDescription> selectQuickSlotRequest, SprintModel sprintModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	private void StopSprint(SprintModel sprintModel)
	{
	}

	public ContextMenuUseSystem()
		: base(0)
	{
	}
}
