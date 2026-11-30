using Core.Updater;
using Models.Models.BattleCharacter;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.HideObject
{
	public class PlayerHideInObjectSoundUpdater : IUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly HideObjectViewDescriptions _viewDescriptions;

		private readonly GameObject _soundEmitter;

		private readonly LocationDescription _location;

		private HideObjectViewDescription _currentHideObjectViewDescription;

		private bool _wasHidden;

		private bool _isInProcess;

		public PlayerHideInObjectSoundUpdater(BattleCharacterModel serverModel, HideObjectViewDescriptions viewDescriptions, GameObject soundEmitter, LocationDescription location)
		{
		}

		public void Update()
		{
		}
	}
}
