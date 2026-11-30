using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public class CharacterHeadManualControlRulesModel
	{
		[CompilerGenerated]
		private readonly ICharacterHeadManualControlRule _003CNeckControlRule_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICharacterHeadManualControlRule _003CHeadControlRule_003Ek__BackingField;

		public ICharacterHeadManualControlRule NeckControlRule
		{
			[CompilerGenerated]
			get
			{
				return _003CNeckControlRule_003Ek__BackingField;
			}
		}

		public ICharacterHeadManualControlRule HeadControlRule
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadControlRule_003Ek__BackingField;
			}
		}

		public CharacterHeadManualControlRulesModel(ICharacterHeadManualControlRule neckControlRule, ICharacterHeadManualControlRule headControlRule)
		{
		}
	}
}
