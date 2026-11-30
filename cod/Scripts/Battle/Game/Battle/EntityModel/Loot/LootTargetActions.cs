using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.LootModel;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Loot
{
	public class LootTargetActions
	{
		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly ILootModel _serverModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly ObserverRequestModel _observerRequestModel;

		[CompilerGenerated]
		private readonly TargetAction _003CLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CArrest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CUnavailableRoleTargetAction_003Ek__BackingField;

		public TargetAction Loot
		{
			[CompilerGenerated]
			get
			{
				return _003CLoot_003Ek__BackingField;
			}
		}

		public TargetAction Arrest
		{
			[CompilerGenerated]
			get
			{
				return _003CArrest_003Ek__BackingField;
			}
		}

		public ITargetAction UnavailableRoleTargetAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUnavailableRoleTargetAction_003Ek__BackingField;
			}
		}

		public LootTargetActions(GlobalModel globalModel, BattleModel battleModel, ILootModel serverModel, BattleScreenContent battleScreenContent)
		{
		}

		private void ArrestLoot()
		{
		}

		private void OpenLoot()
		{
		}

		private void UnavailableWithHighlightBecomeRobber()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
