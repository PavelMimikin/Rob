using System.Collections.Generic;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.SettlementHelperModel;

namespace Game.Battle.EntityModel.Plot
{
	public class PlotInteractTargetProvider : TargetActionsProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IPlotInteractiveActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _entityId;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly bool _isPartyAvailable;

		public PlotInteractTargetProvider(ISettlementHelperModel settlementHelperModel, IPlotInteractiveActions targetActions, IBattleEntitiesModel battleEntitiesModel, int entityId, LocalizationKeys localizationKeys, IPartyMemberAccessModel partyMemberAccessModel, bool isPartyAvailable = false)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
