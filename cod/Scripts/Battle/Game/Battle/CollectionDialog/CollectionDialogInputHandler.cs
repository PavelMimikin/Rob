using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.ModalDialog;
using Game.Global.PlayerPrefsFile;
using Game.Global.TooltipMini;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Game.Shared.Models.Screens;
using Game.UI;
using Models.Models.CollectionTableModel;
using Models.References.Collection;
using Network.Connection;
using UI;
using UnityEngine;

namespace Game.Battle.CollectionDialog
{
	public class CollectionDialogInputHandler : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnCollectClick_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CollectionDialogInputHandler _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRefresh_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CollectionDialogInputHandler _003C_003E4__this;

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

		private readonly int _id;

		private readonly CurrentInventoryModel.CollectionTable _currentInventoryModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly ICollectionTableModel _collectionTableModel;

		private readonly CollectionDialogView _view;

		private readonly InputActions _inputActions;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly IUpdater _updater;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly Text<int> _refreshPopupDescription;

		private readonly GlobalUISoundModel _globalUiSoundModel;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private bool _isGetRewardSending;

		private readonly IScreenModel _dialogModel;

		private bool _isRefreshSending;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		public CollectionDialogInputHandler(int id, CurrentInventoryModel.CollectionTable currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, GlobalModel globalModel, IScreenModel dialogModel, InventoryModels inventoryModels, IRoomConnection battleRoomConnection, BattleUISoundModel battleUiSoundModel, ICollectionTableModel collectionTableModel, CollectionDialogView view, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ClickableItemsModel<CollectionTableSlotDescription> tabsClickableItemsModel, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, PlayerClientModel playerClientModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private void OnClickTab(CollectionTableSlotDescription slotDescription)
		{
		}

		[AsyncStateMachine(typeof(_003COnCollectClick_003Ed__20))]
		private void OnCollectClick()
		{
		}

		private void OnRefreshClick()
		{
		}

		[AsyncStateMachine(typeof(_003CRefresh_003Ed__22))]
		private void Refresh()
		{
		}

		public void Update()
		{
		}
	}
}
