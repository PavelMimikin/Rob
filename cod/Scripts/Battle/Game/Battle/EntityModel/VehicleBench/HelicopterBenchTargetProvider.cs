using System.Collections.Generic;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.PlotHelicopter;
using Models.Models.SettlementHelperModel;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class HelicopterBenchTargetProvider : TargetActionsProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly HelicopterBenchTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly int _entityId;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IReadOnlyList<PlotHelicopterModel> _helicopterSlots;

		private readonly float _summonVisibleDistanceSqr;

		public HelicopterBenchTargetProvider(BattleModel battleModel, HelicopterBenchTargetActions targetActions, int entityId, LocalizationKeys localizationKeys, IReadOnlyList<PlotHelicopterModel> helicopterSlots, float summonVisibleDistanceSqr)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private bool HasAnyVehicle()
		{
			return false;
		}

		private bool CanSummonAny(long publicId)
		{
			return false;
		}
	}
}
