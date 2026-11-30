using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.Equipment.Weapon;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public static class CharacterRenderersRules
	{
		public static RendersVisibleView.Mode GetRenderVisibleMode(CharacterClientModel characterClientModel, IBattleCharacterStateModel battleCharacterStateModel)
		{
			return RendersVisibleView.Mode.Visible;
		}

		public static RendersVisibleView.Mode GetRenderVisibleMode(CharacterClientModel clientModel, BattleCharacterModel serverModel, WeaponViewDescriptions weaponViewDescriptions)
		{
			return RendersVisibleView.Mode.Visible;
		}
	}
}
