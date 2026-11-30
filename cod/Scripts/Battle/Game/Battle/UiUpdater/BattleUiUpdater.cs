using System.Collections.Generic;
using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui;
using Game.Battle.Ui.Aim.Sights;
using Game.Common;
using Game.Global;
using Game.Global.Codex;
using Game.Global.Models.Screens;
using Game.Global.Reputation;
using Game.Global.UI;
using Game.Locations;
using Game.Shared.Models.Screens;
using Game.UI;
using GameStates;
using Models.Data;
using Models.Data.Role;
using Models.References;
using Models.References.Location;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class BattleUiUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public BattleUiUpdater(BattleScreenView battleScreenView, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IBattleUiView uiView, ITopBattleUIView topBattleUIView, TimeModel timeModel, AimPointerView aimPointerView, AimSightsUiView aimSightsUiView, IRoomConnections roomConnections, RoomConnectionInfo battleConnectionInfo, LocationScreenViewModel locationScreenViewModel, LocationDescription locationDescription, CopsRoleData copsRoleData, ShooterData shooterData, IScreenModel reconnectScreenModel, IScreenFactory screenFactory, UiContainersView uiContainersView, IScheduler scheduler, BattleModeDescription battleMode, RenderTexture renderTextureMinimap, IBattleInputDataModel battleInputDataModel, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, ReputationNewAwardModel reputationNewAwardModel, InputActions inputActions, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
