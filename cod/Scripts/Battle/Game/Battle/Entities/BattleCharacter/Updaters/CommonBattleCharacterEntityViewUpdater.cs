using System.Collections.Generic;
using CinemachineTPSO;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.Entities.Car;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.Ui.Aim.Sights;
using Game.Common;
using Game.Global;
using Game.Locations;
using Models.Models.BattleCharacter;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CommonBattleCharacterEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CommonBattleCharacterEntityViewUpdater(GlobalModel globalModel, BattleModel battleModel, long publicId, IBattleEntitiesModel battleEntitiesModel, BattleCharacterEntityView view, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, CharacterClientModel clientModel, BattleCharacterModel characterModel, BattleCharacterModel serverModel, bool isInstantDead, SelectedWeaponModel selectedWeaponModel, ParticleCollection particleCollection, IReadOnlyDictionary<int, CarEntityView> carEntityViews, IReadOnlyDictionary<int, HelicopterEntityView> helicopterEntityViews, LightProbesManager lightProbesManager, AimSightsUiView aimSightsUiView, CinemachineAimingCameraFollow armedAimingCameraFollow, LocationScreenViewModel locationScreenViewModel, AnimatorControllersPool animatorControllersPool, UpdaterPool updaterPool, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
