using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Realm.ConquestSector.Updater
{
	public class ConquestSectorDialogUpdater : IUpdater
	{
		private const int _schedulesCount = 1;

		private readonly CompositeUpdater _updater;

		public ConquestSectorDialogUpdater(RealmModel realmModel, GlobalModel globalModel, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, RectTransform dialogContainer, IRoomConnections roomConnections, InputActions inputActions, InputHandlersManager inputHandlersManager, UpdaterPool updaterPool, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
