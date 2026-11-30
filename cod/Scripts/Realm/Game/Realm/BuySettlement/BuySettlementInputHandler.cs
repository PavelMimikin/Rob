using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.UI;
using Inputs;
using Network.Connection;
using Network.Connections;
using UI;
using UI.InputValidators;

namespace Game.Realm.BuySettlement
{
	public class BuySettlementInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnSettlementNameSubmit_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BuySettlementInputHandler _003C_003E4__this;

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

		private readonly BuySettlementDialogModel _buySettlementDialogModel;

		private readonly GlobalModel _globalModel;

		private readonly BuySettlementView _view;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly IRoomConnection _regionUserConnection;

		private bool _isInProgress;

		private readonly SettlementNameViewDescription _settlementNameViewDescription;

		private readonly ModalInputFieldModel _settlementNameInputField;

		private ModalDialogData _editSettlementDataModel;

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

		public BuySettlementInputHandler(BuySettlementDialogModel buySettlementDialogModel, GlobalModel globalModel, BuySettlementView view, InputActions inputActions, IRoomConnections roomConnections, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, RealmModel realmModel, PointerButtonsItemModel itemsForTooltipModel, WhitespacesTrimInputValidator inputValidator)
		{
		}

		private void CloseDialog()
		{
		}

		private void OnBuy()
		{
		}

		[AsyncStateMachine(typeof(_003COnSettlementNameSubmit_003Ed__12))]
		private void OnSettlementNameSubmit()
		{
		}

		private bool NotifyValidator(string name, out IText error)
		{
			error = null;
			return false;
		}

		private bool FinalValidator(string name, out IText error)
		{
			error = null;
			return false;
		}
	}
}
