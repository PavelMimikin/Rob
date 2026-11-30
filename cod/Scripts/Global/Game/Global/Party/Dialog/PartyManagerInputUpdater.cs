using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Models.DelayedResponsesModel;
using Core.Updater;
using Game.Common;
using Game.Global.Chat;
using Game.Global.ContextActions;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Shared.Models;
using Inputs;
using Models.Models.PublicId;
using Network.Connection;
using Network.Connections;
using UI;
using UnityEngine.Localization;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnKickPlayerButtonClick_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PartyManagerInputUpdater _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003COnLeaveButtonClick_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PartyManagerInputUpdater _003C_003E4__this;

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
		private struct _003COnMakeLeaderButtonClick_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PartyManagerInputUpdater _003C_003E4__this;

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

		private readonly PartyModel _partyModel;

		private readonly PartyManagerDialogModel _partyManagerDialogModel;

		private readonly PartyManagerDialogView _partyManagerDialogView;

		private readonly IRoomConnection _roomConnectionsRegionUser;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly PartyLocalization _partyLocalization;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly PrivateChatContext _privateChatContext;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly PublicIdModel _publicIdModel;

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

		public PartyManagerInputUpdater(PartyManagerDialogModel partyManagerDialogModel, InputActions inputAction, PartyManagerDialogView partyManagerDialogView, ClickButtonView clickButtonView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, GlobalModel globalModel, ChatDialogModel chatDialogModel, ChatLocalization chatLocalization)
		{
		}

		private void OnRemoveFromBlackListClick()
		{
		}

		private void OnAddToBlackListClick()
		{
		}

		private void OnWhisperClick()
		{
		}

		private void Close()
		{
		}

		private void OnInvitePlayerButtonClick()
		{
		}

		private bool ContainMember(long publicId)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COnMakeLeaderButtonClick_003Ed__20))]
		private void OnMakeLeaderButtonClick()
		{
		}

		private void ParseChangeLeaderResponse(string value)
		{
		}

		[AsyncStateMachine(typeof(_003COnKickPlayerButtonClick_003Ed__22))]
		private void OnKickPlayerButtonClick()
		{
		}

		[AsyncStateMachine(typeof(_003COnLeaveButtonClick_003Ed__23))]
		private void OnLeaveButtonClick()
		{
		}

		private void OnContextButtonClick(int index)
		{
		}

		private void Notify(LocalizedString localizedString)
		{
		}
	}
}
