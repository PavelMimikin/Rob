using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Game.Global.UserColor;
using Game.UI;
using UnityEngine;

namespace Game.Global.Chat
{
	public class ChatMessageListUpdater : IUpdater
	{
		private readonly ChatChannelModel _channelModel;

		private readonly ChatDialogView _dialogView;

		private readonly IComponentInstantiateContent<ChatMessageView> _template;

		private readonly ChatViewDescription _chatViewDescription;

		private readonly ClickableItemsModel<ChatMessagePair> _clickableMessages;

		private readonly Dictionary<ChatMessageModel, ChatMessagePair> _visibleMessages;

		private readonly Queue<ChatMessageModel> _scrollMessages;

		private readonly ChatMessageBuildRules _chatMessageBuildRules;

		private bool _isRebuildPending;

		public ChatMessageListUpdater(GlobalModel globalModel, ChatChannelModel channelModel, ChatDialogView dialogView, IComponentInstantiateContent<ChatMessageView> template, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions, ClickableItemsModel<ChatMessagePair> clickableMessages, IRegisterDisposable disposable)
		{
		}

		private void InitScroll()
		{
		}

		private void ClearScroll()
		{
		}

		private void HoldInScroll(ChatMessageModel message)
		{
		}

		private void Destroy(ChatMessageModel model)
		{
		}

		private void Build(ChatMessageModel message, out RectTransform rect)
		{
			rect = null;
		}

		private void PrintMessage(ChatMessageModel message)
		{
		}

		public void Update()
		{
		}
	}
}
