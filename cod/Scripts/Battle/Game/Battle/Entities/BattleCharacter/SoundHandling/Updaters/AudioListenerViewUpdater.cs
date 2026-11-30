using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Global.Cinematic;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Updaters
{
	public class AudioListenerViewUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public AudioListenerViewUpdater(BattleCameraModel cameraModel, BattleScreenContent battleScreenContent, AkGameObj akGameObject, AkRoomAwareObject playerRoomVisitor, IntroCinematicModel introCinematicModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
