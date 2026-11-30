using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityTargetActions
	{
		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly Text<int> _getAccessHint;

		private readonly int _entityId;

		[CompilerGenerated]
		private readonly TargetAction _003CGetAccess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CResetAccess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRepairAccess_003Ek__BackingField;

		public TargetAction GetAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CGetAccess_003Ek__BackingField;
			}
		}

		public TargetAction ResetAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CResetAccess_003Ek__BackingField;
			}
		}

		public TargetAction RepairAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairAccess_003Ek__BackingField;
			}
		}

		public AccessEntityTargetActions(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, AccessEntityViewDescription viewDescription, TargetPriorityViewDescription priority, UnavailableTargetActionsKeys unavailableKeys, int entityId)
		{
		}

		public void UpdateAccessItemCount(int count)
		{
		}

		private void StartGetAccess()
		{
		}

		private void StartResetAccess()
		{
		}

		private void UnavailableGetAccess(LocalizedString invalidNotification, PersonalNotificationActionIds id)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
