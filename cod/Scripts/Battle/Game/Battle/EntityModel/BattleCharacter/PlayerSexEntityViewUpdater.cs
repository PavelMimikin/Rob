using System.Collections.Generic;
using ClientCore.DataTickModel;
using ClientCore.Time;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.Car;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Battle.Ui;
using Game.Battle.Ui.Aim.Sights;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Locations;
using Game.Shared.Models;
using Inputs;
using Models.References.Character.Customizer;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class PlayerSexEntityViewUpdater : IUpdater
	{
		private readonly IBattleUiView _battleUiView;

		private readonly ITopBattleUIView _topBattleUIView;

		private readonly AimPointerView _aimPointerView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly GameObject _mainEventObject;

		private readonly DepthOfField _depthOfField;

		private readonly DeviceModel _deviceModel;

		private readonly BattleScreenContent _screenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleScreenView _battleScreenView;

		private readonly UpdaterPool _updaterPool;

		private readonly TimeModel _time;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly ParticleCollection _particleCollection;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly Dictionary<int, CarEntityView> _carEntityViews;

		private readonly Dictionary<int, HelicopterEntityView> _helicopterEntityViews;

		private readonly Dictionary<int, BattleCharacterEntityView> _characterEntityViews;

		private readonly Dictionary<int, VehicleEntityView> _vehicleCollidersViews;

		private readonly AimSightsUiView _aimSightsUiView;

		private readonly Vignette _vignette;

		private readonly UiContainersView _uiContainersView;

		private readonly IDataTickModel _dataTickModel;

		private readonly CharacterAnimatorControllersPools _animatorControllersPools;

		private IDisposableContent<BattleCharacterEntityView> _viewContent;

		private IUpdater _updater;

		private CharacterSexDescription _wasSex;

		private IRegisterDisposable _registerDisposable;

		public PlayerSexEntityViewUpdater(IBattleUiView battleUiView, ITopBattleUIView topBattleUIView, AimPointerView aimPointerView, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, GameObject mainEventObject, DepthOfField depthOfField, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, BattleScreenView battleScreenView, UpdaterPool updaterPool, TimeModel time, PlayerEntityModel playerEntityModel, IRegisterDisposable registerDisposable, ParticleCollection particleCollection, LocationScreenViewModel locationScreenViewModel, Dictionary<int, CarEntityView> carEntityViews, Dictionary<int, VehicleEntityView> vehicleCollidersViews, Dictionary<int, HelicopterEntityView> helicopterEntityViews, Dictionary<int, BattleCharacterEntityView> characterEntityViews, AimSightsUiView aimSightsUiView, Vignette vignette, UiContainersView uiContainersView, IDataTickModel dataTickModel, CharacterAnimatorControllersPools animatorControllersPools)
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
