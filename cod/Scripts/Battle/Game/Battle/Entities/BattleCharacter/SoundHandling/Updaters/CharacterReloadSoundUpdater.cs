using AK.Wwise;
using Core;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Reloading;
using Game.Battle.EntityModel.BattleCharacter.Views;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters
{
	public class CharacterReloadSoundUpdater : LODUpdater
	{
		private readonly CharacterReloadingModel _reloadingModel;

		private readonly AnimationStateAssistant _stateAssistant;

		private readonly GameObject _soundEmitter;

		private readonly Event _castEvent;

		private readonly Event _postCastEvent;

		private bool _isReloading;

		private int _oldCastIndex;

		public CharacterReloadSoundUpdater(CharacterReloadingModel reloadingModel, BattleCharacterEntityView characterView, BattleCharacterViewDescription characterViewDescription, IRegisterDisposable registerDisposable)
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

		private void ReloadCast()
		{
		}

		private void ReloadPostCast()
		{
		}

		private void StopEvents()
		{
		}
	}
}
