using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.Localization;
using Game.Global.UI;
using Game.Shared.Models;
using Inputs;
using Models.Models.InventorySlotModel;
using Network.Connection;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnDeal_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BarterDialogInputHandler _003C_003E4__this;

			private int _003CrecipeIndex_003E5__2;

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

		private const float _barterDealCooldown = 0.45f;

		private readonly BarterDialogModel _dialogModel;

		private readonly IRoomConnection _battleRoom;

		private readonly BarterDialogView _dialogView;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly LocalizationKeys _localizationKeys;

		private readonly InventoryItemViewDescriptions _inventoryItemsViewDescription;

		private static readonly HashSet<IInventorySlotModel> _slotsToUnset;

		private bool _isInProgress;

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

		public BarterDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, IRoomConnection battleRoom, BarterDialogView dialogView, BattleUISoundModel battleUiSoundModel, PointerButtonsItemModel itemsForTooltipModel, List<RectTransform> rectTransforms, List<PointerButtonView> views, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
		{
		}

		[AsyncStateMachine(typeof(_003COnDeal_003Ed__14))]
		private void OnDeal()
		{
		}

		private void OnRecipeClicked(int index)
		{
		}

		private void OnClose()
		{
		}
	}
}
