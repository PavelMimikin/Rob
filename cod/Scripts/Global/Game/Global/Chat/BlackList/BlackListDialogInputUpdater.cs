using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Common;
using Game.Shared.Models;
using Game.UI;
using Inputs;
using Network.Connection;
using Network.Connections;

namespace Game.Global.Chat.BlackList
{
	public class BlackListDialogInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnRemoveFromBlackListClicked_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BlackListDialogInputUpdater _003C_003E4__this;

			public long publicId;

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

		private readonly BlackListDialogModel _dialogModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IRoomConnection _userRoom;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ChatLocalization _chatLocalization;

		private bool _isRequesting;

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

		public BlackListDialogInputUpdater(BlackListDialogView view, GlobalModel globalModel, GlobalScreenContent content, InputActions actions, ClickableItemsModel<long> publicIds, IRoomConnections roomConnections)
		{
		}

		private void OnClose()
		{
		}

		[AsyncStateMachine(typeof(_003COnRemoveFromBlackListClicked_003Ed__8))]
		private void OnRemoveFromBlackListClicked(long publicId)
		{
		}
	}
}
