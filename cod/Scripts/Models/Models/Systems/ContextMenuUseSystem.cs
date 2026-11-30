using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.ContextMenuUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.Sprint;
using Models.References.Inventory;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "selectedQuickSlot", "quickSlotSelectProgress", "contextMenuUseItemModel", "itemActionProcess", "itemActionRequest", "selectQuickSlotRequest", "sprintModel" })]
	public class ContextMenuUseSystem : System<ValueTuple<SelectedQuickSlotModel, QuickSlotSelectProgressModel, ContextMenuUseItemModel, ItemActionProcessModel, RequestModel<ItemActionTypeDescription>, RequestModel<QuickSlotDescription>, SprintModel>>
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
}
