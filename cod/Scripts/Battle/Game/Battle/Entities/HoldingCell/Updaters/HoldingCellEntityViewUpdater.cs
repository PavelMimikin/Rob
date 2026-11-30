using Core.Updater;
using Game.Battle.Entities.HoldingCell.Models;
using Game.Locations.HoldingCell;

namespace Game.Battle.Entities.HoldingCell.Updaters
{
	public class HoldingCellEntityViewUpdater : IStoppedUpdater
	{
		private readonly IStoppedUpdater _updater;

		public HoldingCellEntityViewUpdater(HoldingCellEntityModel entityModel, HoldingCellView view)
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
