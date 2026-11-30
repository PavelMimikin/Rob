using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanRequestsContainerView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform ScrollContent { get; private set; }

		[field: SerializeField]
		private LocalizeStringEvent Notification { get; set; }

		[field: SerializeField]
		private GameObject NotificationContainer { get; set; }

		public void ShowNotification(LocalizedString notification)
		{
		}

		public void HideNotification()
		{
		}
	}
}
