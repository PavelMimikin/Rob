using ClientCore.DataTickModel;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;

namespace Game.Battle.EntityModel.Loot
{
	public class LootEntityModelUpdater : IUpdater
	{
		private readonly LootClientModel _client;

		private readonly IUpdater _noDataUpdater;

		private readonly IUpdater _updater;

		public LootEntityModelUpdater(LootEntityModel entityModel, IDataTickModel dataTickModel, TimeModel time, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
