using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.TargetHint
{
	public class TargetHintMarkerView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private StateGroup _stateGroup;

		public void SetNormalizedPosition(Vector2 position)
		{
		}

		public void SetAlpha(float alphaNormalized)
		{
		}

		public void SetScale(float value)
		{
		}

		public void SetIsHovered(bool value)
		{
		}

		public void SetActive(bool active)
		{
		}
	}
}
