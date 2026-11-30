using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerCashLootPointTargetActions
	{
		private readonly GameObject _soundEmitter;

		private readonly BattleInputModel _battleInputModel;

		private readonly int _cashLootPointId;

		private readonly CashLootNodeView _view;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003CTakeCashLootAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CArrestCashLootAction_003Ek__BackingField;

		public TargetAction TakeCashLootAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeCashLootAction_003Ek__BackingField;
			}
		}

		public TargetAction ArrestCashLootAction
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCashLootAction_003Ek__BackingField;
			}
		}

		public BuyerCashLootPointTargetActions(int cashLootPointId, CashLootNodeView view, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}

		private void ArrestCashLoot()
		{
		}

		private void TakeCashLoot()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
