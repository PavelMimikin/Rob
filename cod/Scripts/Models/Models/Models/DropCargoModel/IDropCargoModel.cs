using Models.Models.BattleCharacter;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.TransformModel;

namespace Models.Models.DropCargoModel
{
	public interface IDropCargoModel
	{
		void Drop(int characterId);

		void Drop(BattleCharacterModel battleCharacterModel);

		void Drop(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel);

		void DropForward(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel);
	}
}
