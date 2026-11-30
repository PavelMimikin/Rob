using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Battle.Prison.Accusation
{
	public class PrisonAccusationDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PrisonAccusationDialogInputHandler _003C_003E4__this;

			public IMessage message;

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

		private readonly PrisonAccusationDialogModel _dialogModel;

		private readonly PrisonAccusationView _dialogView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IRoomConnections _roomConnections;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private bool _isProgress;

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

		public PrisonAccusationDialogInputHandler(GlobalModel globalModel, PrisonAccusationDialogModel dialogModel, PrisonAccusationView dialogView, InputActions inputActions, IRoomConnections roomConnections, GlobalLocalizationKeys localizationKeys, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private void Close()
		{
		}

		private void Submit()
		{
		}

		private void SubmitSurrender()
		{
		}

		private void SubmitImprisonment()
		{
		}

		private void SubmitDeviation()
		{
		}

		private void CloseAccusation()
		{
		}

		private void SubmitAccusation()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__15))]
		private void SendMessage(IMessage message)
		{
		}
	}
}
