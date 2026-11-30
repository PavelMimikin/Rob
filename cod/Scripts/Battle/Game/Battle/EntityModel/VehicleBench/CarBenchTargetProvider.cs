using System.Collections.Generic;
using Framework.Core.Collections;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.PlotCarModel;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class CarBenchTargetProvider : TargetActionsProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly CarBenchTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly int _entityId;

		private readonly LocalizationKeys _localizationKeys;

		private readonly ReadOnly.List<IPlotCarModel> _carSlots;

		private readonly float _summonVisibleDistanceSqr;

		public CarBenchTargetProvider(BattleModel battleModel, CarBenchTargetActions targetActions, int entityId, LocalizationKeys localizationKeys, ReadOnly.List<IPlotCarModel> carSlots, float summonVisibleDistanceSqr)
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
