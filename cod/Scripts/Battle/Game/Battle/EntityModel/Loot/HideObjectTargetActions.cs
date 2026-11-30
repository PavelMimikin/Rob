using System;
using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References.HideObject;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Loot
{
	public class HideObjectTargetActions
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly LocationHideObjectDescription _hideObjectDescription;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _isRequesting;

		[TupleElementNames(new string[] { "Action", "HideInside", "Search" })]
		[CompilerGenerated]
		private readonly ValueTuple<MultiTargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> _003CHideAndSearch_003Ek__BackingField;

		[TupleElementNames(new string[] { "Action", "HideInside", "Search" })]
		public ValueTuple<MultiTargetAction, TargetActionWithNotificationItem, TargetActionWithNotificationItem> HideAndSearch
		{
			[CompilerGenerated]
			get
			{
				return _003CHideAndSearch_003Ek__BackingField;
			}
		}

		public HideObjectTargetActions(PersonalNotificationModel personalNotificationModel, LocationHideObjectDescription hideObjectDescription, GlobalUISoundModel uiSoundModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}

		private void Hide()
		{
		}

		private void SearchObject()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
