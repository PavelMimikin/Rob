using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.Clan
{
	public class OnlineStatusView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _isOnline;

		[SerializeField]
		private TextMeshProUGUI _onlineLocationDefaultName;

		[SerializeField]
		private TextMeshProUGUI _onlineLocation;

		[Space]
		[SerializeField]
		private TextLabel<int, int> _offlineStatus;

		public void SetOnLocation(LocalizedString currentLocationName)
		{
		}

		public void SetOnSettlement(string settlementName, LocalizedString currentLocationName, string suffix)
		{
		}

		public void SetOffline(TimeSpan timeSpan)
		{
		}

		private void SetOffline(int time, TimeStatus timeStatus)
		{
		}

		private void SetOnlineState(bool isOnline)
		{
		}
	}
}
