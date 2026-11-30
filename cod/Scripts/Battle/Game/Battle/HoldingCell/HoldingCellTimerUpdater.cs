using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacterHoldingCell;

namespace Game.Battle.HoldingCell
{
	public class HoldingCellTimerUpdater : IUpdater
	{
		private readonly HoldingCellTimerView _view;

		private readonly BattleCharacterHoldingCellModel _battleCharacterHoldingCellModel;

		private readonly INow _now;

		private bool _isDetained;

		public HoldingCellTimerUpdater(HoldingCellTimerView view, BattleCharacterHoldingCellModel battleCharacterHoldingCellModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
