using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Framework.Core.Unit;
using Game.Common;
using Game.Global.Chat.BlackList;
using Game.Global.ContextActions;
using Game.Global.Localization;
using Game.Shared.Models;
using Game.UI;
using Inputs;
using Models.Models.PublicId;
using UI;

namespace Game.Global.Chat
{
	public class ChatDialogInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySendChatMessage_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public string chatMessage;

			public ChatDialogInputUpdater _003C_003E4__this;

			public ChatInputModel.RoomInput roomInput;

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

		private const int _previousTab = -1;

		private const int _nextTab = 1;

		private const string _forbiddenInput = "^(?:\\s*<\\/?noparse>\\s*)*$|^\\s*$";

		private readonly ChatDialogModel _chatDialog;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ChatDialogView _view;

		private readonly InputActions _inputActions;

		private readonly ChatLocalization _localization;

		private readonly List<ValueTuple<TabView<Unit>, ChatTab, IText>> _tabViews;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly PrivateChatChannelsModel _privateChatChannelsModel;

		private readonly INow _userNow;

		private readonly PublicIdModel _publicIdModel;

		private readonly SystemChatMessageSource _predictedPrivateChatInput;

		private readonly BlackListModel _blackListModel;

		private readonly BadWordsFilterModel _badWordsFilter;

		private readonly ChatDialogHandleHyperlinksInputRules _hyperlinksInputRules;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly GlobalLocalizationKeys _globalLocalization;

		private bool _isMessageClicked;

		private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler;

		private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler;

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

		public ChatDialogInputUpdater(GlobalModel globalModel, ChatDialogModel chatDialog, ChatDialogView view, InputActions inputActions, ClickableItemsModel<ChatTab> clickableTabs, ChatViewDescription chatViewDescription, List<ValueTuple<TabView<Unit>, ChatTab, IText>> tabViews, ClickableItemsModel<PrivateChannel> privateChannels, ClickableItemsModel<ChatMessagePair> messages, ClickableItemsModel<ContextAction> contextActions, GeneralContextActionRules contextActionRules, GlobalScreenContent globalScreenContent)
		{
		}

		private void OnMessageClicked(ChatMessagePair message)
		{
		}

		private void OnChatSubmit()
		{
		}

		private void OnTouchChatSubmit()
		{
		}

		[AsyncStateMachine(typeof(_003CTrySendChatMessage_003Ed__26))]
		private void TrySendChatMessage(string chatMessage, ChatInputModel.RoomInput roomInput)
		{
		}

		private void Notify(IText text)
		{
		}

		private void OnBackToPrivatesList()
		{
		}

		private void OnChatClose()
		{
		}

		private void OnChatTabClicked(ChatTab tab)
		{
		}

		private void OnPrivateChannelClicked(PrivateChannel privateChannel)
		{
		}

		private void OnTabulationHotkeyClicked()
		{
		}

		private void SwitchToTab(int tabDirection)
		{
		}

		private int GetIndexOfTab(ChatTab tab)
		{
			return 0;
		}

		private void OnContextActionClicked(ContextAction contextAction)
		{
		}

		private void TryToCloseContextOnClickElsewhere()
		{
		}
	}
}
