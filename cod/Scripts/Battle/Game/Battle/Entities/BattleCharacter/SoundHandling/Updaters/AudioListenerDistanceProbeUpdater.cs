using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.SoundHandling;
using Game.Global.Cinematic;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters
{
	public class AudioListenerDistanceProbeUpdater : IUpdater
	{
		private readonly IntroCinematicModel _introCinematicModel;

		private readonly AudioListenerView _listener;

		private readonly AkGameObj _characterProbe;

		private bool _cinematicCameraActive;

		public AudioListenerDistanceProbeUpdater(IntroCinematicModel introCinematicModel, AudioListenerView listener, AkGameObj characterProbe)
		{
		}

		public void Update()
		{
		}
	}
}
