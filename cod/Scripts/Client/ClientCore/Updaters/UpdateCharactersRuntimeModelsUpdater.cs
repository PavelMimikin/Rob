using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.DataModels;
using ClientCore.Time;
using ClientCore.UpdatedEntitiesModel;
using ClientCore.Utils;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Content;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;

namespace ClientCore.Updaters
{
	public class UpdateCharactersRuntimeModelsUpdater : IClientUpdater
	{
		private readonly IDataModels _dataModels;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly int _playerEntityId;

		private readonly TimeModel _time;

		private readonly ContentCacheModel _contentCacheModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

		private readonly Dictionary<int, long> _updatedCharactersByTickIndex;

		private long _lastServerUpdateTs;

		public UpdateCharactersRuntimeModelsUpdater(IDataModels dataModels, WorldEntitiesModel worldEntitiesModel, IUpdatedEntitiesModel updatedEntitiesModel, int playerEntityId, TimeModel time, ContentCacheModel contentCacheModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateCharacterByVehicleSeat(BattleCharacterModel battleCharacterModel)
		{
		}

		private bool NeedUpdateCharacter(BattleCharacterModel battleCharacterModel, IDataModel characterDataModel, out long newDataTickIndex)
		{
			newDataTickIndex = default(long);
			return false;
		}

		private bool IsCharacterChanged(BattleCharacterModel battleCharacterModel, IDataModel characterDataModel, out long newTickIndex)
		{
			newTickIndex = default(long);
			return false;
		}

		private bool IsCharacterVehicleChanged(BattleCharacterModel battleCharacterModel, out long newTickIndex)
		{
			newTickIndex = default(long);
			return false;
		}
	}
}
