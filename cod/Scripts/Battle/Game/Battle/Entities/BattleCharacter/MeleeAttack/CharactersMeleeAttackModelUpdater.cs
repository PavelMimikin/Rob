using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacter;
using Models.Models.MeleeAttack;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class CharactersMeleeAttackModelUpdater : IUpdater
	{
		private readonly CharactersMeleeAttackModel _charactersMeleeAttackModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly MeleeAttackModel _meleeAttackModel;

		private readonly TimeModel _timeModel;

		private readonly ISetNow _now;

		private long _tickIndex;

		private bool _isHandled;

		public CharactersMeleeAttackModelUpdater(CharactersMeleeAttackModel charactersMeleeAttackModel, BattleCharacterModel battleCharacterModel, TimeModel timeModel, ISetNow now)
		{
		}

		public void Update()
		{
		}
	}
}
