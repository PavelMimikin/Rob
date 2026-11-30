using Core;
using Core.Updater;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.CargoExchangeWorkbench;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchTargetHintUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ITargetObject _targetObject;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel;

		private bool _isVisible;

		public CargoExchangeWorkbenchTargetHintUpdater(TargetHintObjectsModel targetHintObjectsModel, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, ITargetObject targetObject, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
