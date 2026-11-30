using ClientCore.AckSnapshots;
using ClientCore.DataTickModel;
using ClientCore.Prediction;
using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Prediction.BattleInputUpdater;
using ClientCore.Prediction.ForceSendBattleInputUpdater;
using ClientCore.Prediction.PredictedInputsModel;
using ClientCore.Prediction.PredictedInputsModelUpdater;
using ClientCore.Prediction.SendBattleInputUpdater;
using ClientCore.Prediction.SimulateNewTickUpdater;
using ClientCore.Prediction.SimulatePreviousTicksUpdater;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.HideObject;
using Game.Battle.Inventory.Progress;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Game.Global.Codex;
using Game.Locations;
using Game.Shared;
using Game.Targets;
using Game.UI;
using GameStates;
using Inputs;
using Models.Models.BattleData;
using Models.Models.CrouchSitDown;
using Models.Models.CrouchStandUp;
using Models.Models.HitBoxes;
using Models.Models.LastSimulatedTickModel;
using Models.Models.SphereCast;
using Models.References;
using Network.Connection;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.Player
{
	public class BattlePlayerUpdater : IUpdater
	{
		private readonly IPredictedInputsModel _predictedInputsModel;

		private readonly IDataTickModel _dataTickModel;

		private readonly IPredictedInputsModelUpdater _predictedInputsModelUpdater;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly IForceSendInputUpdater _forceSendInputUpdater;

		private readonly IBattleInputUpdater _battleInputUpdater;

		private readonly ISendBattleInputUpdater _sendBattleInputDataUpdater;

		private readonly ISimulatePreviousTicksUpdater _simulatePreviousTicksUpdater;

		private readonly ISimulateNewTickUpdater _simulateNewTickUpdater;

		private readonly IUpdater _playerSkeletonUpdater;

		private readonly IUpdater _characterControlEnabledUpdater;

		private readonly IUpdater _inputsUpdater;

		private readonly IUpdater _itemSendMessageUpdater;

		private readonly IUpdater _focusKeeperPositionUpdater;

		private readonly IUpdater _predictionExtraTimeModelUpdater;

		private readonly IUpdater _playerCargoSellsUpdater;

		private readonly IUpdater _hitBoxesUpdater;

		private readonly IUpdater _unsetItemUpdater;

		private readonly IUpdater _containerDeferredOpenUpdater;

		private readonly IUpdater _playerVehicleSpawnersUpdater;

		private readonly IUpdater _playerCopJobViewUpdater;

		private readonly IUpdater _taxPointViewUpdater;

		private readonly IUpdater _clearCharacterInSmokescreenModelUpdater;

		private readonly IUpdater _regularGridUpdater;

		private readonly IUpdater _particleEffectUpdater;

		private readonly IUpdater _trafficLightSystemsUpdater;

		private readonly IUpdater _playerTeleportUpdater;

		private readonly IUpdater _battleToMainMenuUpdater;

		private readonly IUpdater _copsChatUpdater;

		private readonly IUpdater _battleChatInputUpdater;

		private readonly IUpdater _locationConstraintIslandsUpdater;

		private readonly InventoryProgressItemModelUpdater _inventoryProgressUpdater;

		public BattlePlayerUpdater(IBattleInputDataModel battleInputDataModel, IPredictedInputsModel predictedInputsModel, TimeModel time, BattleModel battleModel, GlobalModel globalModel, IDataTickModel dataTickModel, IRoomConnections roomConnections, PredictionSimulationModel predictionSimulationModel, LastSimulatedTickModel lastSimulatedTickModel, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, Transform topDialogParent, RoomConnectionInfo battleConnectionInfo, IRegisterDisposable registerDisposable, BattleScreenContent battleScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, IBattleUiView battleUiView, ITargetSubsystem targetSubsystem, AckSnapshotsModel ackSnapshotsModel, IRoomConnection roomConnection, HideObjectViewsDictionaryModel hideObjectViewsDictionaryModel, HitBoxesModel hitBoxesModel, HitBoxesModel playerDebugHitBoxesModel, BattleModeDescription battleMode, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, GlobalScreenContent globalScreenContent, NetworkStatusModel networkStatusModel, IBattleData battleData, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, BattleSettingsDescription battleSettings, UpdaterPool updaterPool, SphereCastModel sphereCastModel)
		{
		}

		public void Update()
		{
		}
	}
}
