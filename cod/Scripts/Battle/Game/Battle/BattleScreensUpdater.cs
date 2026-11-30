using System.Collections.Generic;
using Core.Pool;
using Core.Updater;

namespace Game.Battle
{
	public class BattleScreensUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private List<IUpdater> _updaters;

		public BattleScreensUpdater Init(BattleModel battleModel, List<IUpdater> updaters)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
