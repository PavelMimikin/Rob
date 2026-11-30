using AK.Wwise;
using Core;
using Game.Battle.Entities.BattleCharacter.SoundHandling.Views;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterFootstepWhenTurningSoundUpdater : LODUpdater
	{
		private readonly FootstepWhenTurningEventView _footstepWhenTurningEventView;

		private readonly Event _footstepWhenTurningSoundEvent;

		private readonly GameObject _soundEmitter;

		public CharacterFootstepWhenTurningSoundUpdater(FootstepWhenTurningEventView footstepWhenTurningEventView, Event footstepWhenTurningSoundEvent, GameObject soundEmitter, IRegisterDisposable registerDisposable)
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
