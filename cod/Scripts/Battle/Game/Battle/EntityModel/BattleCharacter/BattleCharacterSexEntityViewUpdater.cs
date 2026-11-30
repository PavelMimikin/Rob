using System.Collections.Generic;
using Content.Disposable;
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
using Models.References.Character.Customizer;
using Network.Connection;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterSexEntityViewUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenContent _screenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleCharacterEntityModel _battleCharacterEntityModel;

		private readonly ParticleCollection _particleCollection;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IReadOnlyDictionary<int, CarEntityView> _carViews;

		private readonly IReadOnlyDictionary<int, HelicopterEntityView> _helicViews;

		private readonly Dictionary<int, BattleCharacterEntityView> _characterViews;

		private readonly BattleModeDescription _battleMode;

		private readonly AimSightsUiView _aimSightsUiView;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly LightProbesManager _lightProbesManager;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly UpdaterPool _updaterPool;

		private readonly CharacterAnimatorControllersPools _animatorControllersPools;

		private readonly IRoomConnection _roomConnectionBattle;

		private IDisposableContent<BattleCharacterEntityView> _viewContent;

		private IUpdater _updater;

		private CharacterSexDescription _wasSex;

		private IRegisterDisposable _registerDisposable;

		public BattleCharacterSexEntityViewUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, BattleCharacterEntityModel battleCharacterEntityModel, ParticleCollection particleCollection, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, LocationScreenViewModel locationScreenViewModel, IReadOnlyDictionary<int, CarEntityView> carViews, CrouchStandUpModel crouchStandUpModel, IReadOnlyDictionary<int, HelicopterEntityView> helicViews, Dictionary<int, BattleCharacterEntityView> characterViews, BattleModeDescription battleMode, AimSightsUiView aimSightsUiView, UpdaterPool updaterPool, CharacterAnimatorControllersPools animatorControllersPools, IRoomConnection roomConnectionBattle)
		{
		}

		public void Update()
		{
		}

		private void CreateCharacter()
		{
		}

		private void DisposeCharacterView()
		{
		}
	}
}
