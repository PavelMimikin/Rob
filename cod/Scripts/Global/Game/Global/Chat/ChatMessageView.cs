using ColorTheme;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Chat
{
	public class ChatMessageView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text _time;

		[SerializeField]
		private TextLabel<string, string, string> _message;

		[SerializeField]
		[EnumInfo(typeof(ChatMessageContext.ParseSafety))]
		private EnumStateElement<ChatMessageContext.ParseSafety> _safetyState;

		private RectTransform _rectTransform;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		public TextHyperlinkView Hyperlink { get; private set; }

		[field: SerializeField]
		public GraphicsPalette Background { get; private set; }

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public void SetContext(ChatMessageContext context)
		{
		}

		public void SetUnderlineRenderer(UnderlineRenderer underlineRenderer)
		{
		}
	}
}
