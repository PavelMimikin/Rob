using System.Collections.Generic;
using ClientCore.DataTickModel;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.BattleCharacter.Updaters;
using Game.Battle.Entities.Car;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Battle.Ui;
using Game.Battle.Ui.Aim.Sights;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Locations;
using Models.Models.BattleCharacter;
using Models.Models.Health;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerEntityViewUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly CommonBattleCharacterEntityViewUpdater _characterUpdater;

		private readonly HealthModel _healthModel;

		private readonly CompositeUpdater _idleUpdater;

		private readonly CompositeUpdater _deathUpdater;

		private readonly IUpdater _updater;

		public PlayerEntityViewUpdater(IBattleUiView battleUiView, ITopBattleUIView topBattleUIView, AimPointerView aimPointerView, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, GameObject mainEventObject, DepthOfField depthOfField, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BattleScreenView battleScreenView, UpdaterPool updaterPool, TimeModel time, PlayerEntityModel playerEntityModel, BattleCharacterEntityView view, IRegisterDisposable registerDisposable, ParticleCollection particleCollection, LocationScreenViewModel locationScreenViewModel, CharacterSexViewDescription sexViewDescription, Dictionary<int, CarEntityView> carEntityViews, Dictionary<int, VehicleEntityView> vehicleCollidersViews, Dictionary<int, HelicopterEntityView> helicopterEntityViews, AimSightsUiView aimSightsUiView, Vignette vignette, UiContainersView uiContainersView, IDataTickModel dataTickModel, AnimatorControllersPool animatorControllersPool)
		{
		}

		public void Update()
		{
		}

		private void PreloadPlayerWeapons(BattleModel battleModel, BattleScreenContent battleScreenContent, PlayerClientModel clientModel)
		{
		}

		private void PreloadPlayerEmotions(BattleModel battleModel, BattleScreenContent battleScreenContent, BattleCharacterModel playerServerModel)
		{
		}
	}
}
