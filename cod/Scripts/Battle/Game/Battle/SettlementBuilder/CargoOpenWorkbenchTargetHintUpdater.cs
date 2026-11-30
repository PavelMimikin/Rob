using Core;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.CargoOpenWorkbenchSlot;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchTargetHintUpdater : IUpdater
	{
		private readonly ReadOnly.Dictionary<int, CargoOpenWorkbenchSlotModel> _slots;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ITargetObject _targetObject;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private bool _isVisible;

		public CargoOpenWorkbenchTargetHintUpdater(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
