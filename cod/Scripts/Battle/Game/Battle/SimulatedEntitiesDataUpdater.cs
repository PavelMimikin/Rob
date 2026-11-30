using System.Collections.Generic;
using ClientCore.DataUpdatesModel;
using ClientCore.Time;
using Core.Updater;
using Framework.Replication.Data;

namespace Game.Battle
{
	public class SimulatedEntitiesDataUpdater : IUpdater
	{
		private readonly Dictionary<int, IData> _simulatedModels;

		private readonly IDataUpdatesModel _dataUpdatesModel;

		private readonly TimeModel _time;

		private long _dataTickIndex;

		public SimulatedEntitiesDataUpdater(Dictionary<int, IData> simulatedModels, IDataUpdatesModel dataUpdatesModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
