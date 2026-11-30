using Core.Updater;
using Framework.Core.Now;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterSetArrestedAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _viewAnimationView;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private readonly INow _now;

		private bool _isArrestingActive;

		private bool _isGettingArrestedActive;

		private bool _isGettingUpActive;

		private bool _isKnockedOut;

		public CharacterSetArrestedAnimationUpdater(CharacterAnimationView viewAnimationView, BattleCharacterModel battleCharacterModel, INow now)
		{
		}

		public void Update()
		{
		}

		private void ResolveGettingUp()
		{
		}

		private void ResolveArresting()
		{
		}

		private void ResolveGettingArrested()
		{
		}
	}
}
