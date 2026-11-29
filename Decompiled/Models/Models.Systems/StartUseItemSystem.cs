using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.ItemActionProcess;
using Models.Models.QuickSlots;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Models.Systems;

public class StartUseItemSystem : System<(RequestModel<ItemActionTypeDescription> itemActionRequest, CharacterValidationModel validationModel, SelectedQuickSlotModel selectedQuickSlot, QuickSlotsModel quickSlots, ItemActionProcessModel itemActionProcess)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StartUseItemSystem()
		: base(0)
	{
	}
}
