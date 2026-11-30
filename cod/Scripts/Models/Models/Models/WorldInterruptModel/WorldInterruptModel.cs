using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;

namespace Models.Models.WorldInterruptModel
{
	public class WorldInterruptModel : IWorldInterruptModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		public WorldInterruptModel(WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void StopArrest(int entityId, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		public void StopInterruptArresting(int entityId, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		public void StopRevivalCharacter(int entityId, ProlongedInteractionModel prolongedInteractionModel, long now)
		{
		}

		public void StopCloseSafe(int entityId, ProlongedInteractionModel closePanelInteractionModel)
		{
		}

		public void StopRefillEquip(int characterId, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		private bool TryGetCharacter(int entityId, out BattleCharacterModel battleCharacterModel)
		{
			battleCharacterModel = null;
			return false;
		}
	}
}
