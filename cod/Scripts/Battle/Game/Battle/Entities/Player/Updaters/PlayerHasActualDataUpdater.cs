using ClientCore.DataTickModel;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerHasActualDataUpdater : IUpdater
	{
		private const long _ticksGap = 10L;

		private readonly IDataTickModel _dataTickModel;

		private readonly TimeModel _timeModel;

		private readonly PlayerClientModel _playerClientModel;

		public PlayerHasActualDataUpdater(BattleModel battleModel, IDataTickModel dataTickModel, PlayerClientModel playerClientModel)
		{
		}

		public void Update()
		{
		}
	}
}
