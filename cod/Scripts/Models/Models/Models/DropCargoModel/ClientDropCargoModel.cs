using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.TransformModel;

namespace Models.Models.DropCargoModel
{
	public class ClientDropCargoModel : DropCargoModel
	{
		public ClientDropCargoModel(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
			: base(null)
		{
		}

		public override void Drop(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel)
		{
		}

		public override void DropForward(CharacterCargoModel characterCargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel)
		{
		}
	}
}
