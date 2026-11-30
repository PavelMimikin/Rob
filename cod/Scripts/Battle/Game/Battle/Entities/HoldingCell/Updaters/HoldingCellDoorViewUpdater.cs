using Core.Updater;
using Game.Battle.Entities.HoldingCell.Models;
using Game.Locations.HoldingCell;
using Models.Models.HoldingCell;

namespace Game.Battle.Entities.HoldingCell.Updaters
{
	public class HoldingCellDoorViewUpdater : IStoppedUpdater
	{
		private readonly HoldingCellModel _model;

		private readonly HoldingCellView _view;

		private long _lastReleaseTs;

		private bool _inOpenAnimation;

		internal HoldingCellDoorViewUpdater(HoldingCellEntityModel entityModel, HoldingCellView view)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
