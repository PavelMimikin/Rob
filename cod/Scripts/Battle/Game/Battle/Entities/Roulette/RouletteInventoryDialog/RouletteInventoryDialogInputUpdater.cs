using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.CollectionDialog;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Battle.Inventory;
using Game.Global;
using Game.Shared.Models;
using Models.Models.InventoryModel;
using Network.Connection;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteInventoryDialogInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnTakeAllClick_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RouletteInventoryDialogInputUpdater _003C_003E4__this;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly CurrentInventoryModel.RouletteInventory _currentInventoryModel;

		private readonly ChipsInventoryModel _inventoryModel;

		private readonly IInventoryModel _playerInventory;

		private readonly IRoomConnection _roomConnection;

		private readonly List<IUpdater> _updaters;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationError _notificationError;

		private bool _isRequested;

		public RouletteInventoryDialogInputUpdater(CurrentInventoryModel.RouletteInventory currentInventoryModel, ChipsInventoryModel inventoryModel, IInventoryModel playerInventory, GlobalModel globalModel, IRoomConnection roomConnection, InputActions inputActions, RouletteInventoryDialogView view, NotificationError notificationError)
		{
		}

		[AsyncStateMachine(typeof(_003COnTakeAllClick_003Ed__10))]
		private void OnTakeAllClick()
		{
		}

		public void Update()
		{
		}
	}
}
