using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Common;
using Game.Global.Localization;
using Game.Global.Party;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Global.Clan.ClanBattleEnterDialog
{
	public class ClanBattleEnterDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnter_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanBattleEnterDialogInputHandler _003C_003E4__this;

			private Message _003Cmessage_003E5__2;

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

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly ClanBattleEnterDialogModel _dialogModel;

		private readonly InputActions _inputActions;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanBattleEnterDialogView _dialogView;

		private readonly ClanLocalization _clanLocalization;

		private readonly PartyLocalization _partyLocalization;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ChangeBuffer<bool> _dontShowAgain;

		private readonly PartyModel _partyModel;

		private bool _inProgress;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public ClanBattleEnterDialogInputHandler(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClanBattleEnterDialogModel dialogModel, InputActions inputActions, IRoomConnections roomConnections, ClanBattleEnterDialogView dialogView, ClanLocalization clanLocalization, PartyLocalization partyLocalization)
		{
		}

		private void CloseDialog()
		{
		}

		private void OnSubmit()
		{
		}

		[AsyncStateMachine(typeof(_003CEnter_003Ed__19))]
		private void Enter()
		{
		}

		private void SaveAndClose()
		{
		}

		private void SetSkipShowClanBattleEnter(bool result)
		{
		}
	}
}
