using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Models.Models.PrimitiveModel;

namespace Game.Battle.Entities.Player.Updaters
{
	public class AimPointerKillIconTimerUpdater : IUpdater
	{
		private readonly IPrimitiveModel<int> _lastKillTick;

		private readonly KillOtherCharacterModel _killOtherCharacterModel;

		private long _oldValue;

		public AimPointerKillIconTimerUpdater(IPrimitiveModel<int> lastKillTick, KillOtherCharacterModel killOtherCharacterModel)
		{
		}

		public void Update()
		{
		}
	}
}
