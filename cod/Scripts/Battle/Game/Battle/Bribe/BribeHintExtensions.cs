using Models.Models.BattleCharacter;

namespace Game.Battle.Bribe
{
	public static class BribeHintExtensions
	{
		public enum BribeHintState
		{
			Interactive = 0,
			NoBankAccount = 1,
			LimitReached = 2,
			NotEnoughMoney = 3
		}

		public static BribeHintState GetHintState(BattleCharacterModel model)
		{
			return BribeHintState.Interactive;
		}
	}
}
