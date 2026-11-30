using ColorTheme;
using TMPro;
using UI;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Global.UI
{
	public class ResourcePopupView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private GraphicsPalette _textPalette;

		[SerializeField]
		private AlphaCanvasGroupTweenAnimation _canvasAnimation;

		[SerializeField]
		private PositionTweenAnimation _positiveAnimation;

		[SerializeField]
		private PositionTweenAnimation _negativeAnimation;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		[SerializeField]
		private RectTransform _rectTransform;

		public bool IsPlaying
		{
			get
			{
				return false;
			}
		}

		public void SetValueAndPlay(int value)
		{
		}

		public void SetMoneyAndPlay(Money money)
		{
		}

		private void StartAnimation(bool isPositive)
		{
		}

		public void SetRectPosition(Vector2 position)
		{
		}

		private void OnDisable()
		{
		}
	}
}
