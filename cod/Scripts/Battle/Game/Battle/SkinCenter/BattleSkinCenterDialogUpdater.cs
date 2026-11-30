using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.UserInited;
using Game.Locations;
using GameStates;
using Inputs;
using Models.References;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.SkinCenter
{
	public class BattleSkinCenterDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public BattleSkinCenterDialogUpdater(GlobalModel globalModel, IInitedModel regionUserInitedModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, Transform topDialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, BattleScreenContent battleScreenContent, BattleModel battleModel, IRoomConnections roomConnections, RoomConnectionInfo battleConnectionInfo, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
