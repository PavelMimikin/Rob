using Core;
using Core.Updater;
using Game.Battle.EntityModel.TaxPoint;
using Game.Global;
using Game.Targets;
using Models.References;

namespace Game.Battle.Entities.TaxPoint
{
	public class PlayerTaxPointViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PlayerTaxPointViewUpdater(LocationSettlementCashDescription settlementCashDescription, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, TaxPointView view, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
