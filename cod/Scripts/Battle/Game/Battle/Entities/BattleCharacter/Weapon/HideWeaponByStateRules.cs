using Models.Models.BattleCharacterStateModel;
using Models.Models.Emotion;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public static class HideWeaponByStateRules
	{
		public static bool GetIsVisible(IBattleCharacterStateModel battleCharacterStateModel, EmotionModel emotionModel, AnimationStateAssistant animationStateAssistant)
		{
			return false;
		}
	}
}
