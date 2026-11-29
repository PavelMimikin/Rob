using Core.Updater;
using Game.Battle.Inventory;
using Inputs;
using UnityEngine.InputSystem;

namespace Game.Battle.InventoryContainer;

public class InventoryContainerInputHandler : IInputHandler
{
	private readonly InventoryDialogModel _inventoryDialogModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public InventoryContainerInputHandler(InventoryDialogModel inventoryDialogModel, IUpdater mainUpdater, InputAction backAction)
	{
	}

	private void CloseDialog()
	{
	}
}
