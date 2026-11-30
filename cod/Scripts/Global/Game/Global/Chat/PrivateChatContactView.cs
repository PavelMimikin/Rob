using ColorTheme;
using Content.ContentWrappers;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.Chat
{
	public class PrivateChatContactView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Image _notification;

		[SerializeField]
		private GraphicsPalette[] _colorGraphics;

		private RectTransform _rectTransform;

		private PaletteColor _lastColor;

		[field: SerializeField]
		public TMP_Text TextLabel { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public void SetNotificationVisible(bool isVisible)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}

		public void SetColor(PaletteColor color)
		{
		}
	}
}
