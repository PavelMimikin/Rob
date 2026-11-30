using Models.Models.ArrestTarget;
using Models.Models.BattleCharacter;
using Models.Models.Knockout;
using Models.Models.Surrender;
using Models.References;

namespace Models.Utils.Extensions
{
	public static class CharacterKnockoutOrDeathExtensions
	{
		public static CharacterKnockoutOrDeathRobberStateDescription GetRobberState(long now, SurrenderModel targetSurrenderModel, ArrestTargetModel targetArrestModel, KnockoutModel targetKnockoutModel)
		{
			return null;
		}

		public static void Revive(this BattleCharacterModel characterModel, long now)
		{
		}
	}
}
