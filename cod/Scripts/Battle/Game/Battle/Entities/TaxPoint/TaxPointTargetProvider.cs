using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.References;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxPointTargetProvider : TargetProvider
	{
		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TaxPointTargetActions _targetActions;

		private readonly LocationSettlementCashDescription _settlementCashDescription;

		private readonly INow _now;

		public TaxPointTargetProvider(TaxPointTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel, LocationSettlementCashDescription settlementCashDescription, INow now)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
