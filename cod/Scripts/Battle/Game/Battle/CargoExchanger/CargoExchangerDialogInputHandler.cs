using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Battle.CargoExchanger
{
	public class CargoExchangerDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnDeal_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CargoExchangerDialogInputHandler _003C_003E4__this;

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

		private readonly CargoExchangerDialogModel _dialogModel;

		private readonly IRoomConnections _roomConnections;

		private readonly CargoExchangerDialogView _dialogView;

		private readonly GlobalUISoundModel _globalUiSoundModel;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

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

		public CargoExchangerDialogInputHandler(GlobalModel globalModel, CargoExchangerDialogModel dialogModel, InputActions inputActions, IRoomConnections roomConnections, CargoExchangerDialogView dialogView, BattleUISoundModel battleUiSoundModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localization, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		[AsyncStateMachine(typeof(_003COnDeal_003Ed__9))]
		private void OnDeal()
		{
		}

		private void OnClose()
		{
		}
	}
}
