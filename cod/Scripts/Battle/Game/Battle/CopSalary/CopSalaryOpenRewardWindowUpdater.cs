using Core.Updater;

namespace Game.Battle.CopSalary
{
	public class CopSalaryOpenRewardWindowUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ObserverRequestModel _observerRequestModel;

		private bool _hasCopSalary;

		public CopSalaryOpenRewardWindowUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
