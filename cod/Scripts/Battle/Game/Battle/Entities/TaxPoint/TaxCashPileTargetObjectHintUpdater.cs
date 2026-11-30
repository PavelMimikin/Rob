using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxCashPileTargetObjectHintUpdater : IUpdater
	{
		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly ITargetObject _targetObject;

		private readonly SettlementCashModel _settlementCashModel;

		private readonly INow _now;

		private bool _isVisible;

		public TaxCashPileTargetObjectHintUpdater(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, SettlementCashModel settlementCashModel, INow now, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
