using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using JetBrains.Annotations;
using Models.Models.Car;

namespace Game.Battle.Entities.Car
{
	public class CarUpgradesHolderTargetProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CarModel _carServerModel;

		private readonly ICarUpgradesHolderTargetActions _targetActions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly bool _isPlotCar;

		public CarUpgradesHolderTargetProvider(ICarUpgradesHolderTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys, IBattleEntitiesModel battleEntitiesModel, [CanBeNull] CarModel carServerModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
