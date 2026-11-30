using System;
using System.Collections.Generic;
using ClientCore.AckSnapshots.SendAckSnapshotUpdater;
using ClientCore.DataTickModel;
using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time.TimeUpdater;
using ClientCore.UpdatedEntitiesModel;
using ClientCore.Updaters;
using ClientCore.Utils;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Framework.Replication.Data;
using Game.Battle.Entities.Building.Updaters;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Global.UserInited;
using Game.Shared;
using Game.Shared.Models.Screens;
using GameStates;
using Inputs;
using Models.ClientNotification;
using Models.Models.Content;
using Models.Models.HitBoxes;
using Models.Models.LastSimulatedTickModel;
using Models.Models.PhysicsScene;
using Models.Models.PhysicsSceneInitialize;
using Models.References;
using Models.References.Location;
using Network.Config;
using Network.Connection;
using Network.Connections;
using UnityEngine;

namespace Game.Battle
{
	public class BattleUpdater : IUpdater
	{
		private readonly BattleScreenView _view;

		private readonly InputHandlersManager _inputs;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly IRoomConnection _roomConnection;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly IBattleInputDataModel _battleInputDataModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly HitBoxesModel _playerDebugHitBoxesModel;

		private readonly List<ClientNotification> _clientNotifications;

		private readonly LastSimulatedTickModel _lastSimulatedTickModel;

		private readonly DataTickModel _dataTickModel;

		private readonly IUpdater _targetUpdater;

		private readonly IUpdater _inVehicleTargetUpdater;

		private readonly ITimeUpdater _timeUpdater;

		private readonly IUpdater _battleEntitiesModelUpdater;

		private readonly IUpdater _battleEntitiesUpdater;

		private readonly IUpdater _battleNoneBuildingNpcsUpdater;

		private readonly IUpdater _simulatedEntitiesDataUpdater;

		private readonly IUpdater _physicsSceneEntitiesUpdater;

		private readonly IUpdater _copSalaryIconUpdater;

		private readonly IUpdater _copSalaryOpenRewardWindowUpdater;

		private readonly Dictionary<int, IUpdater> _entitiesModelsUpdaters;

		private readonly Dictionary<int, IUpdater> _entitiesViewsUpdaters;

		private readonly Dictionary<int, IStoppedUpdater> _entitiesViewsStoppedUpdaters;

		private readonly Dictionary<int, IData> _simulatedModels;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IUpdater _battleCharacterControllerColliderUpdater;

		private readonly IUpdater _battleCharacterControllerRigidBodyEnabledUpdater;

		private readonly IUpdater _deadReckoningTimelineUpdater;

		private readonly IUpdater _disconnectionInfoUpdater;

		private readonly IUpdater _battlePlayerUpdater;

		private readonly ISendAckSnapshotUpdater _sendAckSnapshotUpdater;

		private readonly IUpdater _battleLocationEnvironmentUpdater;

		private readonly IUpdater _battleCameraUpdater;

		private readonly IUpdater _locationBreakableEffectsViewUpdater;

		private readonly IUpdater _battleUiUpdater;

		private readonly IUpdater _spawnCarUpdater;

		private readonly IUpdater _spawnHelicopterUpdater;

		private readonly IUpdater _uiViewUpdater;

		private readonly IUpdater _battlePredictionEntitiesUpdater;

		private readonly IUpdater _helicopterStatsUpdater;

		private readonly IUpdater _vehicleStatsUpdater;

		private readonly GlobalModel _globalModel;

		private readonly StartGameModel _startGameModel;

		private readonly BattleScreenFactory _battleScreenFactory;

		private readonly IUpdater _clientNotificationsUpdater;

		private readonly IUpdater _settlementNotificationsUpdater;

		private readonly IUpdater _confiscationCountdownUpdater;

		private readonly IUpdater _battlePassContentLoadingUpdater;

		private readonly IUpdater _loadingModelUpdater;

		private readonly IUpdater _networkStatusUpdater;

		private readonly IUpdater _battleNetworkQualityAnalyticsUpdater;

		private readonly IUpdater _battleAimTargetUpdater;

		private readonly IUpdater _shotBlockedUpdater;

		private readonly IUpdater _regionUserNotificationUpdater;

		private readonly IUpdater _regionUserReliableNotificationsUpdater;

		private readonly IUpdater _battleCinematicUpdater;

		private readonly IUpdater _vehiclesSearchCollisionPointsUpdater;

		private readonly IUpdater _characterHideObjectAnimationUpdater;

		private readonly IUpdater _carSettingsCheatUpdater;

		private readonly IUpdater _helicopterSettingsCheatUpdater;

		private readonly IUpdater _battlePartyUpdater;

		private readonly IUpdater _partyBuffModelUpdater;

		private readonly IUpdater _windowViewsUpdater;

		private readonly IUpdater _switchSoundStateUpdater;

		private readonly IUpdater _disableBattleCameraUpdater;

		private readonly IUpdater _battleTextureQualityUpdater;

		private readonly IUpdater _uiCameraRenderTypeViewUpdater;

		private readonly IUpdater _battleDataCacheUpdater;

		private readonly IUpdater _bollardActiveUpdater;

		private readonly PhysicsSceneInitializeModel _physicsSceneInitializeModel;

		private readonly IUpdater _battleDataModelUpdater;

		private readonly IUpdater _charactersInVehiclesModelUpdater;

		private readonly IUpdater _inventoryReopenUpdater;

		private readonly IUpdater _minimapRendererFeatureUpdater;

		private readonly IUpdater _locationPlotsGenerationUpdater;

		private readonly IUpdater _clanBattleUpdater;

		private readonly IUpdater _grenadeTrajectoryUpdater;

		private readonly IUpdater _grenadePathViewUpdater;

		private readonly IUpdater _grenadePathHitPreviewUpdater;

		private readonly IClientUpdater _locationPlotSpotsUpdater;

		private readonly IUpdater _batttleEntitiesViewUpdaters;

		private readonly IUpdater _battleObserverUpdater;

		private readonly IUpdater _subscribeRealmInfoUpdater;

		private readonly IUpdater _mailboxModelUpdater;

		private readonly IUpdater _mailIndicationModelUpdater;

		private readonly IUpdater _paymentsDeliveryUpdater;

		private readonly IUpdater _teleportRotationUpdater;

		private readonly IUpdater _lodControllerModelUpdater;

		private readonly IUpdater _lodControllerViewUpdater;

		private readonly IUpdater _burnoutSmokeVfxUpdater;

		private readonly IUpdater _uiVisibleCheatUpdater;

		private readonly Dictionary<int, IClientUpdater> _plotColliderUpdaters;

		private readonly Action<BattleModel> _registerBattleModelForTesters;

		private readonly GameConfig _gameConfig;

		private readonly IUpdater _chatRestrictionUpdater;

		private readonly IUpdater _locationChatInputUpdater;

		private readonly IUpdater _locationChatModelUpdater;

		private readonly IUpdater _constraintSolverUpdater;

		private readonly IUpdater _clearNotificationUpdater;

		private readonly IUpdater _chatNewMessageSoundUpdater;

		private readonly IUpdater _battleEventsDuplicateInGeneralChatUpdater;

		private readonly IUpdater _clanLogsDuplicateInGeneralChatUpdater;

		private readonly IUpdater _partyLogsDuplicateInGeneralChatUpdater;

		private readonly IUpdater _systemLogsDuplicateInGeneralChatUpdater;

		private readonly IUpdater _prisonUpdater;

		private readonly IUpdater _tutorialUpdater;

		private readonly IUpdater _leaveOnAfkUpdater;

		private readonly IUpdater _codexUpdater;

		private readonly IUpdater _locationEventsUpdater;

		private readonly IUpdater[] _locationSoundsUpdater;

		private readonly UpdateCharactersRuntimeModelsUpdater _updateCharactersRuntimeModelsUpdater;

		private readonly UpdateSimulatedCharactersRuntimeModelsUpdater _updateSimulatedCharactersRuntimeModelsUpdater;

		private readonly UpdateVehiclesRuntimeModelsUpdater _updateVehiclesRuntimeModelsUpdater;

		private readonly IUpdater _dialogInteractionInstaller;

		private readonly IUpdater _sqrDistanceUpdater;

		private readonly IUpdater _voiceChatUpdater;

		private readonly IUpdater _antiCheatUpdater;

		private readonly IUpdater _locationIntroUpdater;

		private readonly IUpdater _logUpdater;

		private readonly IUpdater _localizedSoundBankUpdater;

		private readonly ClanBattleLootObjectUpdater _clanBattleLootObjectUpdater;

		private bool _isBattleInputDisabled;

		public BattleUpdater(INow now, GlobalModel globalModel, IInitedModel regionInitedModel, StartGameModel startGameModel, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, GameObject mainEventObject, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, InputActions inputActions, InputHandlersManager inputs, RoomConnectionInfo battleConnectionInfo, NetworkStatusModel networkStatusModel, IScreenModel reconnectScreenModel, UiContainersView uiContainersView, Action<BattleModel> registerBattleModelForTesters, LocationDescription location, GameConfig gameConfig)
		{
		}

		private void LoadServerContent(BattleModeDescription battleMode, LocationDescription location, ContentCacheModel contentCacheModel, BattleScreenContent battleScreenContent)
		{
		}

		private void LoadServerContentItem<TContent>(NotInstantiateLoadedContent<TextAsset> contentTextAsset, ContentDelegates.TryParse<TContent> parseContentFunc, Action<TContent> cacheFunc)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
