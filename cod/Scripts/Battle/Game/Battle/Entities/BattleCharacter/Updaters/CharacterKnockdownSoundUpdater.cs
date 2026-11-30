using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterKnockdownSoundUpdater : LODUpdater
	{
		private readonly KnockdownModel _knockdownModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly INow _now;

		private readonly BattleCharacterViewDescription _characterViewDescription;

		private readonly GameObject _soundEmitter;

		private bool _isKnocked;

		public CharacterKnockdownSoundUpdater(KnockdownModel knockdownModel, IBattleCharacterStateModel stateModel, INow now, BattleCharacterViewDescription characterViewDescription, GameObject soundEmitter)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private bool GetIsKnocked()
		{
			return false;
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
