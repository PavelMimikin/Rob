using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot.RentDialog
{
	public class RentPlotDialogUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public RentPlotDialogUpdater(BattleModel battleModel, GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, RectTransform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
