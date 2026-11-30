using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.Car;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.Ui.Aim.Sights;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.References;
using Network.Connection;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BattleCharacterEntityViewUpdater(BattleCharacterEntityView view, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, BattleCharacterEntityModel battleCharacterEntityModel, ParticleCollection particleCollection, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, CharacterSexViewDescription sexViewDescription, IReadOnlyDictionary<int, CarEntityView> carViews, CrouchStandUpModel crouchStandUpModel, IReadOnlyDictionary<int, HelicopterEntityView> helicopterViews, BattleModeDescription battleMode, LightProbesManager lightProbesManager, AimSightsUiView aimSightsUiView, LocationScreenViewModel locationScreenViewModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, AnimatorControllersPool animatorControllersPool, IRoomConnection roomConnectionBattle)
		{
		}

		public void Update()
		{
		}
	}
}
