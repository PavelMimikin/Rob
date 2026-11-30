using UnityEngine;

namespace UI
{
	public class HighlightAnimationView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		[SerializeField]
		private Animation _pointerAnimation;

		private bool? _isActive;

		private void OnEnable()
		{
		}

		public void SetState(bool isActive)
		{
		}

		public void SetTarget(RectTransform target, bool shouldChangeSize = false)
		{
		}
	}
}
