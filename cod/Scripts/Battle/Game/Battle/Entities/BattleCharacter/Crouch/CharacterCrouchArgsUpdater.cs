using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using IK;

namespace Game.Battle.Entities.BattleCharacter.Crouch
{
	public class CharacterCrouchArgsUpdater : IUpdater
	{
		private readonly BlendArgs _blendArgs;

		private readonly CharacterCrouchModel _characterCrouchModel;

		public CharacterCrouchArgsUpdater(BlendArgs blendArgs, CharacterCrouchModel characterCrouchModel)
		{
		}

		public void Update()
		{
		}
	}
}
