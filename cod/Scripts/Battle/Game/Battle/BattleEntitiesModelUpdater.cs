using System.Collections.Generic;
using ClientCore.ApplyDataUpdater;
using ClientCore.DataModel;
using ClientCore.DataModels;
using ClientCore.DataTickModel;
using ClientCore.DataUpdatesModel;
using ClientCore.Models.BattleEntityDataModels;
using ClientCore.Prediction;
using ClientCore.UpdatedEntitiesModel;
using Core.Updater;
using Framework.Replication.Data;
using Game.Global;
using Models.Data;
using Models.Models.LastSimulatedTickModel;
using Models.References;

namespace Game.Battle
{
	public class BattleEntitiesModelUpdater : IUpdater
	{
		private readonly int _playerEntityId;

		private readonly BattleCharacterData _playerBattleCharacterData;

		private readonly BattleUserTypeDescription _playerUserType;

		private readonly BattleModeDescription _battleMode;

		private readonly IDataModels _dataModels;

		private readonly IBattleEntityDataModels _battleEntityDataModels;

		private readonly IDataTickModel _dataTickModel;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		private readonly IDictionary<int, IData> _simulatedModels;

		private readonly EntityDataPool<BattleCharacterData> _battleCharacterDataPool;

		private readonly LastSimulatedTickModel _lastSimulatedTickModel;

		private readonly IDataUpdatesModel _dataUpdatesModel;

		private readonly ReceivedRequestsModel _receivedRequestsModel;

		private readonly GlobalModel _globalModel;

		private bool _isSelfSettlementAndSector;

		private PlotSlotDescription _plotSlot;

		public BattleEntitiesModelUpdater(int playerEntityId, BattleCharacterData playerBattleCharacterData, BattleModeDescription battleMode, IDataModels dataModels, IDataTickModel dataTickModel, IUpdatedEntitiesModel updatedEntitiesModel, IBattleEntitiesModel battleEntitiesModel, PredictionSimulationModel predictionSimulationModel, IDictionary<int, IData> simulatedModels, LastSimulatedTickModel lastSimulatedTickModel, IDataUpdatesModel dataUpdatesModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void CreatePlayerCharacterModel()
		{
		}

		private void CreateModel(int id, IDataModel dataModel)
		{
		}

		private void CreateLocationReplicationGroup(LocationReplicationGroupData data)
		{
		}

		private void InitializeLastSimulatedTick()
		{
		}

		private void UpdateSimulatedData(int id, IData data)
		{
		}
	}
}
