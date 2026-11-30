using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.EntityModel.VehicleLoot;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.VehicleLoot
{
	public class VehicleLootTargetActions
	{
		private readonly BattleModel _battleModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly VehicleLootEntityModel _entityModel;

		private readonly int _entityId;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ObserverRequestModel _observerRequestModel;

		[CompilerGenerated]
		private readonly ITargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CArrest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CUnavailableRole_003Ek__BackingField;

		public ITargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public ITargetAction Arrest
		{
			[CompilerGenerated]
			get
			{
				return _003CArrest_003Ek__BackingField;
			}
		}

		public ITargetAction UnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CUnavailableRole_003Ek__BackingField;
			}
		}

		public VehicleLootTargetActions(GlobalModel globalModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, VehicleLootEntityModel entityModel, BattleScreenContent battleScreenContent)
		{
		}

		private void UnavailableWithHighlightBecomeRobber()
		{
		}

		private void UnavailableOpenLootTrunk()
		{
		}

		private void UnavailableTakeCargoTrunk()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void ArrestAction()
		{
		}

		private void OpenLoot()
		{
		}

		private void TakeCargo()
		{
		}

		private bool CanOpenLoot()
		{
			return false;
		}

		private bool CanTakeCargo()
		{
			return false;
		}
	}
}
