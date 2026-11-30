using Core.Updater;
using Game.Global.Clan.Model;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanRequestsNotificationUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly GameObject[] _views;

		private bool _isVisible;

		public ClanRequestsNotificationUpdater(ClanModel clanModel, ClanDialogModel dialogModel, GameObject[] views)
		{
		}

		public void Update()
		{
		}

		private bool GetIsVisible()
		{
			return false;
		}
	}
}
