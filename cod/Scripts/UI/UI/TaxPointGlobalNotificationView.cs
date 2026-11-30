using TMPro;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace UI
{
	public class TaxPointGlobalNotificationView : MonoBehaviour, INotificationView
	{
		private enum ActiveType
		{
			Hide = 0,
			Visible = 1
		}

		[SerializeField]
		private TweenGroup _showAnim;

		[SerializeField]
		private TweenGroup _hideAnim;

		[SerializeField]
		private EnumStateElement<ActiveType> _visibleState;

		[SerializeField]
		private TextMeshProUGUI _notification;

		[SerializeField]
		private long _delay;

		private float _currentTime;

		private bool _needHide;

		public bool IsActive { get; private set; }

		public void SetActive(bool isActive)
		{
		}

		public void SetNotification(string notification)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		public void Reset()
		{
		}
	}
}
