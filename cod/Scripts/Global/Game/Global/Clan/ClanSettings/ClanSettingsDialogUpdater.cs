using Core;
using Core.Updater;
using Game.Common;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsDialogUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public ClanSettingsDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable, Transform dialogContainer, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, ICoinsReadonlyModel coinsModel)
		{
		}

		public void Update()
		{
		}
	}
}
