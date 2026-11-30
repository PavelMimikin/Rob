using Game.Battle.Emotion.Views;
using Game.Battle.PlayerContextMenu.Enums;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Battle.PlayerContextMenu.View
{
	public class ContextMenuButtonView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _localizeStringEvent;

		[SerializeField]
		private Image _image;

		[field: SerializeField]
		public ContextMenuButtonType ContextMenuButtonType { get; private set; }

		[field: SerializeField]
		public ButtonAnimatorView ButtonAnimatorView { get; private set; }

		public void SetLocalizedString(LocalizedString localizedString)
		{
		}

		public void SetIcon(Sprite sprite)
		{
		}
	}
}
