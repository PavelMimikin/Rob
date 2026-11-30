using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Inputs;
using Network.Connections;
using UI;

namespace Game.Battle.EntityModel.BankManager
{
	public class OpenBankAccountInfoDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOpenBankAccountMessage_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public OpenBankAccountInfoDialogInputHandler _003C_003E4__this;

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

		private readonly OpenBankAccountDialogModel _dialogModel;

		private readonly IRoomConnections _roomConnections;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalization;

		private readonly NotificationError _notificationError;

		private readonly CompositeButtonView _openButton;

		private bool _isSendingMessage;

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

		public OpenBankAccountInfoDialogInputHandler(GlobalModel globalModel, OpenBankAccountDialogModel dialogModel, InputActions inputActions, OpenBankAccountInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
		{
		}

		private void OnOpenBankAccount()
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenBankAccountMessage_003Ed__9))]
		private void SendOpenBankAccountMessage()
		{
		}

		private void CloseDialog()
		{
		}
	}
}
