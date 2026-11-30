using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Inventory;
using Inputs;
using UnityEngine.InputSystem;

namespace Game.Battle.InventoryContainer
{
	public class InventoryContainerInputHandler : IInputHandler
	{
		private readonly InventoryDialogModel _inventoryDialogModel;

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

		public InventoryContainerInputHandler(InventoryDialogModel inventoryDialogModel, IUpdater mainUpdater, InputAction backAction)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
