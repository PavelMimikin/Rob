using Framework.Core.Now;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.SettlementHelperModel;
using Models.References.Location.LocationTraders;

namespace Game.Battle.EntityModel.Plot
{
	public class LaptopTargetProvider : TargetProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly NPCDescription _description;

		private readonly IPlotInteractiveActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _entityId;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly INow _now;

		private readonly bool _isPartyAvailable;

		public LaptopTargetProvider(BattleModel battleModel, LocationNpcDescription description, IPlotInteractiveActions targetActions, LocalizationKeys localizationKeys, bool isPartyAvailable = false)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
