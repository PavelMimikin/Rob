using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.PrimitiveModel;
using Models.References.Battle;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterCopRoleAnimationUpdater : IUpdater
	{
		private readonly IPrimitiveModel<PlayerRoleDescription> _characterModelRole;

		private readonly CharacterAnimationView _view;

		private bool _isCop;

		public CharacterCopRoleAnimationUpdater(IPrimitiveModel<PlayerRoleDescription> characterModelRole, CharacterAnimationView view)
		{
		}

		public void Update()
		{
		}

		private void SetView()
		{
		}
	}
}
