using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Target;
using Models.Models.QuickSlots;
using Models.References.Inventory;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Updaters.Keyboard;

public class ScrollWeaponAndItemsInputUpdater : IUpdater
{
	private readonly List<(QuickSlotDescription description, InputModel input)> _quickSlotsList;

	private readonly InputAction _actionsPrevItem;

	private readonly InputAction _actionsNextItem;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly PreferredTargetModel _preferredTargetModel;

	public ScrollWeaponAndItemsInputUpdater(QuickSlotsInputModel quickSlotsInputModel, InputAction actionsPrevItem, InputAction actionsNextItem, BattleModel battleModel)
	{
	}

	public void Update()
	{
	}

	private void ScrollInput(int direction, QuickSlotsModel quickSlotsModel, QuickSlotDescription selectedSlot)
	{
	}
}
