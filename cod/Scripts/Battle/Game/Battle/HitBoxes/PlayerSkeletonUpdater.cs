using ClientCore.Time;
using Core.Updater;
using Models.Models.Content;
using Models.References;

namespace Game.Battle.HitBoxes
{
	public class PlayerSkeletonUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ContentCacheModel _contentCache;

		private readonly TimeModel _time;

		private readonly BattleModeDescription _battleMode;

		public PlayerSkeletonUpdater(IBattleEntitiesModel battleEntitiesModel, ContentCacheModel contentCache, TimeModel time, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}
	}
}
