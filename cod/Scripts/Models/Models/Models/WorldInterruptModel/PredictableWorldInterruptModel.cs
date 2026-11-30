using Models.Models.ProlongedInteraction;

namespace Models.Models.WorldInterruptModel
{
	public class PredictableWorldInterruptModel : IWorldInterruptModel
	{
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
	}
}
