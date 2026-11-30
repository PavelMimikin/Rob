using Models.Prediction.BattleInput;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public interface IInterruptAction
	{
		void Interrupt(BattleInputModel battleInputModel);

		void UpdateInterruptData()
		{
		}
	}
}
