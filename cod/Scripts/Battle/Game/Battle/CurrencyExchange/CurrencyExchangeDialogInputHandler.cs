using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnExchange_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CurrencyExchangeDialogInputHandler _003C_003E4__this;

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

		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly CurrencyExchangeDialogView _dialogView;

		private readonly IRoomConnections _roomConnections;

		private readonly GlobalUISoundModel _globalUiSoundModel;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private bool _isRequesting;

		private readonly ValueTuple<InputMask, IUpdater>[] _defaultHandler;

		private readonly ValueTuple<InputMask, IUpdater>[] _inputFieldHandler;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			get
			{
				return null;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public CurrencyExchangeDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, InputModel tooltipInputModel, InputActions inputActions, IRoomConnections roomConnections, UpdaterPool updaterPool, CurrencyExchangeDialogView dialogView, GlobalLocalizationKeys globalLocalizationKeys, IRegisterDisposable registerDisposable)
		{
		}

		private void OnAmountValueChanged()
		{
		}

		private void OnIncreaseAmount()
		{
		}

		private void OnDecreaseAmount()
		{
		}

		private void OnExchangeButton()
		{
		}

		[AsyncStateMachine(typeof(_003COnExchange_003Ed__19))]
		private void OnExchange()
		{
		}

		private void OnClose()
		{
		}
	}
}
