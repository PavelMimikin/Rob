using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Inputs;
using Models.Models.InteractRaycast;
using Models.References;
using Network.Connections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Battle.Laptop
{
	public class LaptopDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly IUpdater _shopBuyUpdater;

		private readonly Scene _activeScene;

		public LaptopDialogUpdater(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform dialogContainer, InteractRaycastModel interactRaycastModel, InputHandlersManager inputHandlersManager, Camera uiCamera, LocationScreenViewModel locationScreenViewModel, IRoomConnections roomConnections, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
