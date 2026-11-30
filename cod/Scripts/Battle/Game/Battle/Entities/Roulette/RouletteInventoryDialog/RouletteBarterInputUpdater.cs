using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Entities.Roulette.RouletteBarter;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Battle.Inventory;
using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Shared.Models;
using Models.Models.InventoryModel;
using Models.References.Roulette;
using Network.Connection;
using UI;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteBarterInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnExchangeConfirm_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RouletteBarterInputUpdater _003C_003E4__this;

			public RouletteChipDescription chipDescription;

			public int amount;

			public bool isSellingChips;

			public int recipeIndex;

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

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly CurrentInventoryModel.RouletteInventory _currentInventoryModel;

		private readonly IInventoryModel _playerInventory;

		private readonly TabData<RouletteInventoryDialogView.RouletteTab> _currentTab;

		private readonly RouletteBarterModel _barterModel;

		private readonly IRoomConnection _roomConnection;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly InputActions _inputActions;

		private readonly InventoryKeys _inventoryKeys;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationError _notificationError;

		private readonly List<IUpdater> _updaters;

		private readonly CompositeButtonView _exchangeButton;

		private bool _isRequested;

		public RouletteBarterInputUpdater(CurrentInventoryModel.RouletteInventory currentInventoryModel, IInventoryModel playerInventory, TabData<RouletteInventoryDialogView.RouletteTab> currentTab, RouletteBarterModel barterModel, GlobalModel globalModel, BattleModel battleModel, IRoomConnection roomConnection, InputActions inputActions, RouletteInventoryDialogView view, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys)
		{
		}

		private void OnExchangeClick()
		{
		}

		[AsyncStateMachine(typeof(_003COnExchangeConfirm_003Ed__17))]
		private void OnExchangeConfirm(RouletteChipDescription chipDescription, int amount, bool isSellingChips, int recipeIndex)
		{
		}

		private void OnRecipeClicked(int index)
		{
		}

		public void Update()
		{
		}
	}
}
