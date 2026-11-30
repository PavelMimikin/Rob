using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.TransformModel;

namespace Models.Models.DropCargoModel
{
	public abstract class DropCargoModel : IDropCargoModel
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		protected DropCargoModel(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		{
		}

		public void Drop(int characterId)
		{
		}

		public void Drop(BattleCharacterModel battleCharacterModel)
		{
		}

		public abstract void Drop(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel);

		public abstract void DropForward(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel);
	}
}
