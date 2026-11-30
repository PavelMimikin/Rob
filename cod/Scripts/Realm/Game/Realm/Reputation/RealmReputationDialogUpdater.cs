using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Realm.Reputation
{
	public class RealmReputationDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public RealmReputationDialogUpdater(GlobalModel globalModel, RealmScreenContent screenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRoomConnections roomConnections, InputActions inputActions, InputHandlersManager inputHandlersManager, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
