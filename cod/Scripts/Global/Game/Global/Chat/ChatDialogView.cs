using Framework.Core.Unit;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Chat
{
	public class ChatDialogView : MonoBehaviour
	{
		public enum ChatScreen
		{
			Messenger = 0,
			PrivatesList = 1
		}

		public enum ListState
		{
			ShowList = 0,
			ShowEmpty = 1
		}

		public enum ChatInputState
		{
			Common = 0,
			Blocked = 1,
			Private = 2
		}

		[field: SerializeField]
		public LocalizeStringEvent ChatTitleLabel { get; private set; }

		[field: SerializeField]
		public InputFieldView ChatInput { get; private set; }

		[field: SerializeField]
		public TMP_Text CharacterLimitCounterLabel { get; private set; }

		[field: SerializeField]
		public TMP_Text PrivateChatNicknameBreadcrumb { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent ChatInputWarning { get; private set; }

		[field: SerializeField]
		public RectTransform MessagesParent { get; private set; }

		[field: SerializeField]
		public RectTransform PrivatesParent { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(ChatScreen))]
		public EnumStateElement<ChatScreen> StateScreen { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(ListState))]
		public EnumStateElement<ListState> StatePrivatesList { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(ChatInputState))]
		public EnumStateElement<ChatInputState> StateChatInput { get; private set; }

		[field: SerializeField]
		public ClickButtonView BackToPrivatesList { get; private set; }

		[field: SerializeField]
		public ChatSegmentScroll Scroll { get; private set; }

		[field: SerializeField]
		public UnderlineRenderer HyperlinkCanvasRenderer { get; private set; }

		[field: SerializeField]
		public StateElementBase PositionByMembersState { get; private set; }

		[field: SerializeField]
		public TabView<Unit> General { get; private set; }

		[field: SerializeField]
		public TabView<Unit> Party { get; private set; }

		[field: SerializeField]
		public TabView<Unit> Private { get; private set; }

		[field: SerializeField]
		public TabView<Unit> Clan { get; private set; }

		[field: SerializeField]
		public TabView<Unit> Battle { get; private set; }

		[field: SerializeField]
		public TabView<Unit> Police { get; private set; }

		[field: SerializeField]
		public ChatContextView ChatContextView { get; private set; }
	}
}
