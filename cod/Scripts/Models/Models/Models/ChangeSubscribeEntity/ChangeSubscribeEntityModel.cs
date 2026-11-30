using System.Collections.Generic;
using Models.Models.BattleCharacter;
using Models.Models.InteractRaycast;
using Models.Models.InteractableObjectOpened;
using Models.Models.SubscribeEntity;
using Models.Models.WorldEntities;

namespace Models.Models.ChangeSubscribeEntity
{
	public class ChangeSubscribeEntityModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly List<int> _idsToRemove;

		public ChangeSubscribeEntityModel(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel)
		{
		}

		public bool CheckStartSubscribe(int subscriberId, int subscribeEntityId, long now)
		{
			return false;
		}

		public bool CheckSubscribeFilter(int subscriberId, int subscribeEntityId)
		{
			return false;
		}

		public bool CheckSubscribeDistance(int subscriberId, int subscribeEntityId)
		{
			return false;
		}

		private bool CheckSubscribeFilter(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel)
		{
			return false;
		}

		private bool CheckSubscribeDistanceStart(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel)
		{
			return false;
		}

		private bool CheckSubscribeDistanceStop(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel)
		{
			return false;
		}

		private bool CheckRaycast(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel, long now)
		{
			return false;
		}

		public void StartSubscribe(int subscriberId, int subscribeEntityId)
		{
		}

		public void StopSubscribe(int subscriberId, int subscribeEntityId)
		{
		}

		private void RemoveVehicleTrunkInteractingCharacter(int characterId, int vehicleTrunkId)
		{
		}

		private void RemoveStorageBoxInteractingCharacter(int characterId, int subscribeEntityId)
		{
		}

		private void RemovePlotContainerInteractingCharacter(int characterId, int subscribeEntityId)
		{
		}

		private bool TryGetTrunkOpenedModel(int vehicleEntityId, out InteractableObjectOpenedModel trunkOpenedModel)
		{
			trunkOpenedModel = null;
			return false;
		}

		public void RemoveSubscriber(int subscriberId)
		{
		}

		public void RemoveSubscribeEntity(int subscribeEntityId)
		{
		}
	}
}
