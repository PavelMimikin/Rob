using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

namespace Game.Battle.Laptop
{
	public class LaptopInputHandler : IInputHandler
	{
		private readonly LaptopDialogModel _dialogModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public LaptopInputHandler(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, CurrentInventoryModel.Trader currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions inputActions, LaptopDialogView view, ClickButtonView closeButton, LaptopDialogModel dialogModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ItemTooltipView tooltipView, Camera uiCamera, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
