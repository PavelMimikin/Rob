using Core;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using UnityEngine;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class ShotSoundMarkersUpdater : LODUpdater
	{
		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly BattleCharacterEntityModel _characterModel;

		private readonly SoundMarkerDescription _soundMarkerDescription;

		private readonly Transform _rootTransform;

		private readonly SoundMarkerModel _soundMarkerModel;

		public ShotSoundMarkersUpdater(SoundMarkersModel soundMarkersModel, BattleCharacterEntityModel characterModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BattleCharacterEntityView view, IRegisterDisposable registerDisposable)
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
