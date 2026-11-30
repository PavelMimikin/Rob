using Game.Global.Clan;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Realm.Notifications.Views
{
	public class RealmSectorConquestNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private Animation _animation;

		[Header("Clan Info")]
		[SerializeField]
		private TextMeshProUGUI _clanName;

		[SerializeField]
		private ClanEmblemView _clanEmblem;

		[Header("Notification")]
		[SerializeField]
		private TextLabel<string> _notificationText;

		[SerializeField]
		private GameObject _notificationDescription;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void Show(string clanName, Sprite clanEmblem, string sectorName)
		{
		}

		private void Update()
		{
		}

		public void Reset()
		{
		}
	}
}
