using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.ItemActionProcess;
using Models.Models.LookDirection;
using Models.Models.PocketsModel;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.ThrowableItemCooldown;
using Models.Models.TransformModel;
using Models.References.Grenade;
using Models.References.Inventory;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"itemActionProcess", "selectedQuickSlot", "pockets", "validationModel", "cooldownModel", "throwGrenadeRequest", "transformModel", "lookDirectionModel", null, null,
		null, null
	})]
	public class FinishThrowItemSystem : System<ValueTuple<ItemActionProcessModel, SelectedQuickSlotModel, IPocketsModel, CharacterValidationModel, ThrowableItemCooldownModel, RequestModel<ValueTuple<GrenadeDescription, Vector3, Vector3>>, ITransformModel, ValueTuple<LookDirectionModel>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private bool TryGetItem(SelectedQuickSlotModel selectedQuickSlotModel, IPocketsModel pocketsModel, out InventoryItemDescription inventoryItemDescription)
		{
			inventoryItemDescription = null;
			return false;
		}

		public FinishThrowItemSystem()
			: base(0)
		{
		}
	}
}
