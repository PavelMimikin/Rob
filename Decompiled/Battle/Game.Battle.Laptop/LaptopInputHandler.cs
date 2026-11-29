using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Inputs;
using Models.Models.InventoryModel;
using Models.References;
using Network.Connection;
using UI;
using UnityEngine;

namespace Game.Battle.Laptop;

public class LaptopInputHandler : IInputHandler
{
	private readonly LaptopDialogModel _dialogModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public LaptopInputHandler(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, CurrentInventoryModel.Trader currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions inputActions, LaptopDialogView view, ClickButtonView closeButton, LaptopDialogModel dialogModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ItemTooltipView tooltipView, Camera uiCamera, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
	{
	}

	private void CloseDialog()
	{
	}
}
