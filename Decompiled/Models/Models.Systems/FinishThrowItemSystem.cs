using System.Numerics;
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

namespace Models.Systems;

public class FinishThrowItemSystem : System<(ItemActionProcessModel itemActionProcess, SelectedQuickSlotModel selectedQuickSlot, IPocketsModel pockets, CharacterValidationModel validationModel, ThrowableItemCooldownModel cooldownModel, RequestModel<(GrenadeDescription, Vector3, Vector3)> throwGrenadeRequest, ITransformModel transformModel, LookDirectionModel lookDirectionModel)>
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
