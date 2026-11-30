using Framework.Core.Now;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.DefenseBlock;
using Models.Models.SettlementHelperModel;
using UnityEngine.Localization;

namespace Game.Battle.Entities.DefenseBlock
{
	public class PlotDefenseBlockTargetProvider : TargetProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly DefenseBlockPublicModel _publicDefenseBlock;

		private readonly PlotDefenseBlockTargetActions _targetActions;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _privateDefenseBlockId;

		private readonly int _publicDefenseBlockId;

		private readonly LocalizationKeys _localizationKeys;

		private readonly INow _now;

		private readonly LocalizedString _requireItemNotification;

		public PlotDefenseBlockTargetProvider(DefenseBlockPublicModel publicDefenseBlock, PlotDefenseBlockTargetActions targetActions, BattleModel battleModel, int privateDefenseBlockId, int publicDefenseBlockId, LocalizationKeys localizationKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
