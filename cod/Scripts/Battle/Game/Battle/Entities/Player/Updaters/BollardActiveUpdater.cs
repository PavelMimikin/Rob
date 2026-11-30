using Core.Updater;
using Game.Battle.Entities.Player.Bollard;
using Models.Data.Role;

namespace Game.Battle.Entities.Player.Updaters
{
	public class BollardActiveUpdater : IUpdater
	{
		private readonly BollardActiveModel _bollardActiveModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CopsRoleData _copsRoleData;

		public BollardActiveUpdater(BollardActiveModel bollardActiveModel, IBattleEntitiesModel battleEntitiesModel, CopsRoleData copsRoleData)
		{
		}

		public void Update()
		{
		}
	}
}
