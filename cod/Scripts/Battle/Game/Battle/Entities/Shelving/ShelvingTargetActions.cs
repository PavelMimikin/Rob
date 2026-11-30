using System;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.DeferredOpen;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.Shelving;
using Models.Prediction.BattleInput;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingTargetActions
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly ShelvingsOpenModel _shelvingsOpenModel;

		private readonly ShelvingModel _shelvingModel;

		private readonly GameObject _shelvingSoundEmitter;

		private readonly ShelvingViewDescriptions _shelvingViewDescriptions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly DeferredOpenModel _deferredOpenModel;

		[TupleElementNames(new string[] { "Action", "Open", "TakeCargo" })]
		[CompilerGenerated]
		private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> _003CInteractDefault_003Ek__BackingField;

		[TupleElementNames(new string[] { "Action", "Open", "TakeCargo", "Repair" })]
		[CompilerGenerated]
		private readonly ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem, TargetActionWithNotificationItem> _003CInteractWithRepair_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CPutCargoOnShelvingAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CBreach_003Ek__BackingField;

		[TupleElementNames(new string[] { "Action", "Open", "TakeCargo" })]
		public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> InteractDefault
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDefault_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "Action", "Open", "TakeCargo", "Repair" })]
		public ValueTuple<ITargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem, TargetActionWithNotificationItem> InteractWithRepair
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractWithRepair_003Ek__BackingField;
			}
		}

		public TargetAction PutCargoOnShelvingAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargoOnShelvingAction_003Ek__BackingField;
			}
		}

		public TargetAction Breach
		{
			[CompilerGenerated]
			get
			{
				return _003CBreach_003Ek__BackingField;
			}
		}

		public ShelvingTargetActions(GlobalModel globalModel, BattleModel battleModel, ShelvingModel shelvingModel, BattleScreenContent content, GameObject shelvingSoundEmitter)
		{
		}

		private void OpenShelving()
		{
		}

		private void BreachShelving()
		{
		}

		private void TakeCargo()
		{
		}

		private void PutCargoOnShelving()
		{
		}

		private void RepairShelving()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
