using AK.Wwise;
using Models.Models.Crouch;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterCrouchSoundUpdater : LODUpdater
	{
		private readonly CrouchModel _crouchModel;

		private readonly Event _soundEvent;

		private readonly GameObject _soundEmitter;

		private bool _isInCrouchState;

		public CharacterCrouchSoundUpdater(CrouchModel crouchModel, GameObject soundEmitter, Event soundEvent)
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
