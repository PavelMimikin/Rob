using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Game.Global.UI
{
	public class ChosenCompositeButtonView : CompositeButtonView
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private TextMeshProUGUI _text;

		private bool _isSelected;

		[field: SerializeField]
		public NewContentIndicatorView ContentIndicatorView { get; private set; }

		private void OnEnable()
		{
		}

		public void SetVisual(Sprite sprite)
		{
		}

		public void SetVisual(LocalizedString localizedString)
		{
		}

		public void SetVisualPlacement(Vector2 sizeDelta, Vector2 pivot, Vector2 anchoredPosition)
		{
		}

		public void SetSelected(bool value)
		{
		}

		public void UnsetVisual()
		{
		}
	}
}
