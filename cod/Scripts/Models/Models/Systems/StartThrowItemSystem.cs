using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.ItemActionProcess;
using Models.Models.QuickSlots;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "itemActionRequest", "validationModel", "selectedQuickSlot", "quickSlots", "itemActionProcess" })]
	public class StartThrowItemSystem : System<ValueTuple<RequestModel<ItemActionTypeDescription>, CharacterValidationModel, SelectedQuickSlotModel, QuickSlotsModel, ItemActionProcessModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StartThrowItemSystem()
			: base(0)
		{
		}
	}
}
