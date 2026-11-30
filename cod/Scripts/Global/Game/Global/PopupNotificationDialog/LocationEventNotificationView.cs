using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Game.Global.PopupNotificationDialog
{
	public class LocationEventNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private LocalizedString _startEventTitle;

		[SerializeField]
		private LocalizedString _finishEventTitle;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private TMP_Text _text;

		[SerializeField]
		private Image _icon;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void Play(bool isStarted, string eventName, Sprite icon)
		{
		}

		private void Update()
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
