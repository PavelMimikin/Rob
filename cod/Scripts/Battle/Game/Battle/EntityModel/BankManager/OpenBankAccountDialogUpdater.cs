using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Inputs;
using Models.Models.InteractRaycast;
using Models.Models.VigilantNpc;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.EntityModel.BankManager
{
	public class OpenBankAccountDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public OpenBankAccountDialogUpdater(BattleModel battleModel, GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, RectTransform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, RegisterDisposable registerDisposable)
		{
		}

		private static VigilantNpcModel GetVigilantNpcModel(IBattleEntitiesModel battleEntitiesModel, int bankManagerEntityId)
		{
			return null;
		}

		private void SetPrice(OpenBankAccountInfoDialogView dialogView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
