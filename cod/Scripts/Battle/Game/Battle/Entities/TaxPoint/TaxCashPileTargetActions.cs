using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxCashPileTargetActions
	{
		private readonly SettlementCashEntityModel _entity;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		[CompilerGenerated]
		private readonly TargetAction _003CTakeCash_003Ek__BackingField;

		public TargetAction TakeCash
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCash_003Ek__BackingField;
			}
		}

		public TaxCashPileTargetActions(BattleScreenContent content, SettlementCashEntityModel entity, BattleModel battleModel, GlobalModel globalModel)
		{
		}

		private void LootCash()
		{
		}

		private void Unavailable(LocalizedString error, PersonalNotificationActionIds id)
		{
		}
	}
}
