using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.TweenAnimation;

namespace Game.Global.PopupNotificationDialog
{
	public class IconNotificationView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<int> _notificationsCountText;

		[SerializeField]
		private GameObject _notificationsCountObject;

		[SerializeField]
		private LocalizeStringEvent _notificationMessageText;

		[SerializeField]
		private TweenAnimation _animation;

		public bool IsPlaying
		{
			get
			{
				return false;
			}
		}

		public void SetActive(bool isActive)
		{
		}

		public void ShowNotification(LocalizedString localizedMessage)
		{
		}

		public void SetCount(int count)
		{
		}
	}
}
