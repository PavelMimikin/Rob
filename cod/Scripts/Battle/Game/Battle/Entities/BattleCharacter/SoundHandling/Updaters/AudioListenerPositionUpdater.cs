using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters
{
	public class AudioListenerPositionUpdater : IUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly Transform _audioListenerTransform;

		public AudioListenerPositionUpdater(BattleCameraModel cameraModel, Transform audioListenerTransform)
		{
		}

		public void Update()
		{
		}
	}
}
