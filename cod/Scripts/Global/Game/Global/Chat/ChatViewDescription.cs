using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Global.Chat.BlackList;
using Game.Global.ModalDialog.Button;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.Chat
{
	public class ChatViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		private class RegionBadWordsFilters
		{
			[SerializeField]
			public string Region;

			[SerializeField]
			public BadWordsPostprocessorViewDescription[] Filters;
		}

		[SerializeField]
		private AssetReference _keyboardMouseChat;

		[SerializeField]
		private AssetReference _keyboardMessage;

		[SerializeField]
		private AssetReference _keyboardMiniMessage;

		[SerializeField]
		private AssetReference _keyboardChatContact;

		[SerializeField]
		private AssetReference _keyboardChatContext;

		[SerializeField]
		private AssetReference _keyboardChatContextAction;

		[SerializeField]
		private AssetReference _keyboardBlackListDialog;

		[SerializeField]
		private AssetReference _keyboardBlackListItem;

		[Space]
		[SerializeField]
		private AssetReference _touchChat;

		[SerializeField]
		private AssetReference _touchMessage;

		[SerializeField]
		private AssetReference _touchMiniMessage;

		[SerializeField]
		private AssetReference _touchChatContact;

		[SerializeField]
		private AssetReference _touchChatContext;

		[SerializeField]
		private AssetReference _touchChatContextAction;

		[SerializeField]
		private AssetReference _touchBlackListDialog;

		[SerializeField]
		private AssetReference _touchBlackListItem;

		[Space]
		[SerializeField]
		private List<RegionBadWordsFilters> _badWordsFiltersByRegion;

		[SerializeField]
		private RegionBadWordsFilters _fallbackBadWordsFilters;

		[SerializeField]
		private string[] _spamWords;

		[SerializeField]
		private string[] _spamLinkPatterns;

		private readonly Dictionary<string, BadWordsPostprocessorViewDescription[]> _badWordsFilters;

		public CachedLoadedComponentContent<ChatDialogView> KeyboardChat { get; private set; }

		public PooledLoadedComponentContent<ChatMessageView> KeyboardMessage { get; private set; }

		public PooledLoadedComponentContent<ChatMessageView> KeyboardMiniMessage { get; private set; }

		public PooledLoadedComponentContent<PrivateChatContactView> KeyboardChatContact { get; private set; }

		public CachedLoadedComponentContent<ChatContextView> KeyboardChatContext { get; private set; }

		public PooledLoadedComponentContent<ButtonView> KeyboardChatContextAction { get; private set; }

		public CachedLoadedComponentContent<BlackListDialogView> KeyboardBlackListDialogView { get; private set; }

		public PooledLoadedComponentContent<BlackListItemView> KeyboardBlackListItemView { get; private set; }

		public CachedLoadedComponentContent<ChatDialogView> TouchChat { get; private set; }

		public PooledLoadedComponentContent<ChatMessageView> TouchMessage { get; private set; }

		public PooledLoadedComponentContent<ChatMessageView> TouchMiniMessage { get; private set; }

		public PooledLoadedComponentContent<PrivateChatContactView> TouchChatContact { get; private set; }

		public CachedLoadedComponentContent<ChatContextView> TouchChatContext { get; private set; }

		public PooledLoadedComponentContent<ButtonView> TouchChatContextAction { get; private set; }

		public CachedLoadedComponentContent<BlackListDialogView> TouchBlackListDialogView { get; private set; }

		public PooledLoadedComponentContent<BlackListItemView> TouchBlackListItemView { get; private set; }

		[field: SerializeField]
		public ChatLocalization ChatLocalization { get; private set; }

		[field: SerializeField]
		public ChatColorsViewDescription ChatColorsViewDescription { get; private set; }

		public IReadOnlyList<string> SpamWords
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<string> SpamLinkPatterns
		{
			get
			{
				return null;
			}
		}

		public BadWordsPostprocessorViewDescription[] GetBadWordsFilters(string region)
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
