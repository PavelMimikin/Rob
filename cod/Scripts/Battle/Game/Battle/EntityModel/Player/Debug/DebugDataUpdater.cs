using ClientCore.DataModel;
using Core.Updater;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugDataUpdater : IUpdater
	{
		private readonly IDataModel _dataModel;

		private long _dataTickIndex;

		public DebugDataUpdater(IDataModel dataModel)
		{
		}

		public void Update()
		{
		}
	}
}
