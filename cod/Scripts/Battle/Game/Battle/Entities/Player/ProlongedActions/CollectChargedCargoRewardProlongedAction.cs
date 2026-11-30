using Game.Battle.SettlementBuilder;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class CollectChargedCargoRewardProlongedAction : IProlongedAction, IInterruptAction
	{
		private readonly ProlongedInteractionModel _model;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly CargoChargeWorkbenchViewDescriptions _cargoChargeWorkbenchViewDescriptions;

		public LocalizedString Label
		{
			get
			{
				return null;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public long Duration
		{
			get
			{
				return 0L;
			}
		}

		public CollectChargedCargoRewardProlongedAction(ProlongedInteractionModel model, WorldEntitiesModel worldEntitiesModel, CargoChargeWorkbenchViewDescriptions cargoChargeWorkbenchViewDescriptions)
		{
		}

		public void Interrupt(BattleInputModel battleInputModel)
		{
		}
	}
}
