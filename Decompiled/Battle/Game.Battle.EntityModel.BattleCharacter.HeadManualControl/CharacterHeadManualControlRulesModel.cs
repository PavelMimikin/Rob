namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public class CharacterHeadManualControlRulesModel
{
	public ICharacterHeadManualControlRule NeckControlRule { get; }

	public ICharacterHeadManualControlRule HeadControlRule { get; }

	public CharacterHeadManualControlRulesModel(ICharacterHeadManualControlRule neckControlRule, ICharacterHeadManualControlRule headControlRule)
	{
	}
}
