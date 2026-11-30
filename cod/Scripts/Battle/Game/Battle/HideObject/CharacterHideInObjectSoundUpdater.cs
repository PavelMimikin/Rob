using Core;
using Models.Models.BattleCharacter;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.HideObject
{
	public class CharacterHideInObjectSoundUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly HideObjectViewDescriptions _viewDescriptions;

		private readonly GameObject _soundEmitter;

		private readonly LocationDescription _location;

		private HideObjectViewDescription _currentDescription;

		private bool _isInProcess;

		public CharacterHideInObjectSoundUpdater(BattleCharacterModel serverModel, HideObjectViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, GameObject soundEmitter, LocationDescription location)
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

		private void UpdateSounds(HideObjectViewDescription currentDescription, bool isInProcess)
		{
		}

		private void OnDispose()
		{
		}
	}
}
