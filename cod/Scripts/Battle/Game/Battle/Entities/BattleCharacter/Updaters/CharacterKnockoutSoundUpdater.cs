using AK.Wwise;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterKnockoutSoundUpdater : LODUpdater
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private readonly Event _soundEvent;

		private readonly GameObject _objectEventView;

		private BattleCharacterState _state;

		public CharacterKnockoutSoundUpdater(IBattleCharacterStateModel stateModel, GameObject objectEventView, Event soundEvent)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
