using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using GameStates;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Realm.SkinCenter
{
	public class RealmSkinCenterDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public RealmSkinCenterDialogUpdater(GlobalModel globalModel, RealmScreenContent screenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, Transform topDialogContainer, IRoomConnections roomConnections, RoomConnectionInfo regionUserConnectionInfo, InputActions inputActions, InputHandlersManager inputHandlersManager, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
