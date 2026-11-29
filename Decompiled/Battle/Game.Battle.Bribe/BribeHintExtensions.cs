using Models.Models.BattleCharacter;

namespace Game.Battle.Bribe;

public static class BribeHintExtensions
{
	public enum BribeHintState
	{
		Interactive,
		NoBankAccount,
		LimitReached,
		NotEnoughMoney
	}

	public static BribeHintState GetHintState(BattleCharacterModel model)
	{
		return BribeHintState.Interactive;
	}
}
