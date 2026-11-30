using Core;
using Core.Updater;
using Game.Common;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Clan.ClanInvitePopup
{
	public class ClanInvitePopupUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ClanInvitePopupUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform popupContainer, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections)
		{
		}

		public void Update()
		{
		}
	}
}
