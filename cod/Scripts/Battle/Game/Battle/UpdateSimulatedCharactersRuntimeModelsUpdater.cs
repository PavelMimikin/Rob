using System.Numerics;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.Content;
using Models.Models.Helicopter;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;

namespace Game.Battle
{
	public class UpdateSimulatedCharactersRuntimeModelsUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _time;

		private readonly ContentCacheModel _contentCacheModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

		private readonly ReadOnly.Dictionary<int, CarModel> _cars;

		private readonly ReadOnly.Dictionary<int, HelicopterModel> _helicopters;

		public UpdateSimulatedCharactersRuntimeModelsUpdater(WorldEntitiesModel worldEntitiesModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, ContentCacheModel contentCacheModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateCharacterByVehicleSeat(long simulatedTickIndex, BattleCharacterModel battleCharacterModel)
		{
		}

		private bool TryGetCharacterSimulatedModel(int entityId, out BattleCharacterModel battleCharacterModel)
		{
			battleCharacterModel = null;
			return false;
		}

		private bool TryGetVehiclePivotTransform(int vehicleEntityId, long simulatedTickIndex, out Vector3 pivotWorldPosition, out Quaternion pivotWorldOrientation)
		{
			pivotWorldPosition = default(Vector3);
			pivotWorldOrientation = default(Quaternion);
			return false;
		}
	}
}
