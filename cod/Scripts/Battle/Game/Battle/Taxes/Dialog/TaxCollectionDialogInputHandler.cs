using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Battle.Taxes.Dialog
{
	public class TaxCollectionDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendTakeTaxMessage_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public TaxCollectionDialogInputHandler _003C_003E4__this;

			public Message message;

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

		private readonly TaxCollectionDialogModel _dialogModel;

		private readonly TaxCollectionDialogView _dialogView;

		private readonly GlobalUISoundModel _globalUiSoundModel;

		private readonly BattleUISoundModel _battleUsSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IRoomConnections _roomConnections;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly Dictionary<TaxType, Action> _takeTaxHandlers;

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

		public TaxCollectionDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, TaxCollectionDialogModel dialogModel, TaxCollectionDialogView dialogView, IRoomConnections roomConnections, InputActions inputActions, GlobalLocalizationKeys localizationKeys)
		{
		}

		private void TakeTax()
		{
		}

		[AsyncStateMachine(typeof(_003CSendTakeTaxMessage_003Ed__10))]
		private void SendTakeTaxMessage(Message message)
		{
		}

		private void Close()
		{
		}
	}
}
