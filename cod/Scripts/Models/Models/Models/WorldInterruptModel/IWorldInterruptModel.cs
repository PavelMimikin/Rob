using Models.Models.ProlongedInteraction;

namespace Models.Models.WorldInterruptModel
{
	public interface IWorldInterruptModel
	{
		void StopArrest(int entityId, ProlongedInteractionModel prolongedInteractionModel);

		void StopInterruptArresting(int entityId, ProlongedInteractionModel prolongedInteractionModel);

		void StopRevivalCharacter(int entityId, ProlongedInteractionModel prolongedInteractionModel, long now);

		void StopCloseSafe(int entityId, ProlongedInteractionModel closePanelInteractionModel);

		void StopRefillEquip(int characterId, ProlongedInteractionModel prolongedInteractionModel);
	}
}
