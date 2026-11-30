using AK.Wwise;
using Core;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterDefenseBlockActionsSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly GameObject _soundEmitter;

		private readonly BattleCharacterViewDescription _characterViewDescription;

		private bool _isInProcess;

		private Event _currentEvent;

		public CharacterDefenseBlockActionsSoundUpdater(BattleCharacterModel battleCharacterModel, GameObject soundEmitter, BattleCharacterViewDescription characterViewDescription, IRegisterDisposable registerDisposable)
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

		private void StopCurrentEvent()
		{
		}
	}
}
