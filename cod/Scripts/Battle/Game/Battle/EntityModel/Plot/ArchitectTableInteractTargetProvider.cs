using System.Collections.Generic;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.Plot;
using Models.Models.SettlementHelperModel;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.Plot
{
	public class ArchitectTableInteractTargetProvider : TargetActionsProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IPlotInteractiveActions _targetActions;

		private readonly TargetAction _evictAction;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _plotId;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly InventoryItemDescription _evictPriceItem;

		public ArchitectTableInteractTargetProvider(ISettlementHelperModel settlementHelperModel, IPlotInteractiveActions targetActions, TargetAction evictAction, IBattleEntitiesModel battleEntitiesModel, int plotId, LocalizationKeys localizationKeys, IPartyMemberAccessModel partyMemberAccessModel)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private void ValidateUseAction(BattleCharacterModel playerServerModel, List<ITargetAction> actions)
		{
		}

		private void ValidateEvictAction(List<ITargetAction> actions, BattleCharacterModel playerServerModel, int playerid)
		{
		}

		private PlotModel TryGetPlotModel()
		{
			return null;
		}
	}
}
